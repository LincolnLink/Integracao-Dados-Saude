using IntegracaoDadosSaude.Application.DTOs.Clinical.Procedure;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;

namespace IntegracaoDadosSaude.Application.Services.Clinical
{
    public class ProcedureService : IProcedureService
    {
        private readonly IProcedureRepository _procedureRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Encounter> _encounterRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProcedureService(
            IProcedureRepository procedureRepository,
            IGenericRepository<Patient> patientRepository,
            IGenericRepository<Encounter> encounterRepository,
            IUnitOfWork unitOfWork)
        {
            _procedureRepository = procedureRepository;
            _patientRepository = patientRepository;
            _encounterRepository = encounterRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProcedureDto>> GetAllAsync()
        {
            var procedures = await _procedureRepository
                .GetAllWithDetailsAsync();

            return procedures.Select(MapToDto).ToList();
        }

        public async Task<ProcedureDto?> GetByIdAsync(Guid id)
        {
            var procedure = await _procedureRepository
                .GetByIdWithDetailsAsync(id);

            return procedure is null
                ? null
                : MapToDto(procedure);
        }

        public async Task<IEnumerable<ProcedureDto>> GetByPatientIdAsync(
            Guid patientId)
        {
            var procedures = await _procedureRepository
                .GetByPatientIdAsync(patientId);

            return procedures.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<ProcedureDto>> GetByEncounterIdAsync(
            Guid encounterId)
        {
            var procedures = await _procedureRepository
                .GetByEncounterIdAsync(encounterId);

            return procedures.Select(MapToDto).ToList();
        }

        public async Task<ProcedureDto> CreateAsync(CreateProcedureDto dto) =>
            await SaveNewAsync(dto, null) ?? throw new InvalidOperationException();

        public async Task<bool> ImportAsync(Guid id, CreateProcedureDto dto) =>
            await SaveNewAsync(dto, id) is not null;

        // Somente a importação pode fornecer o ID. A API continua gerando um novo.
        private async Task<ProcedureDto?> SaveNewAsync(CreateProcedureDto dto, Guid? sourceId)
        {
            if (sourceId == Guid.Empty) throw new ArgumentException("ID de origem vazio.");
            var id = sourceId ?? Guid.NewGuid();
            var procedure = new Procedure
            {
                Id = id
            };

            await ApplyDtoAsync(procedure, dto);

            if (sourceId.HasValue && await GetByIdAsync(id) is { } existing)
            {
                ImportComparison.EnsureSame(existing, MapToDto(procedure));
                return null;
            }

            await _procedureRepository.AddAsync(procedure);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(procedure);
        }

        public async Task<bool> UpdateAsync(
            Guid id,
            UpdateProcedureDto dto)
        {
            var procedure = await _procedureRepository
                .GetByIdForUpdateAsync(id);

            if (procedure is null)
                return false;

            if (!Guid.TryParse(dto.Id, out var resourceId) ||
                resourceId != id)
            {
                throw new ArgumentException(
                    "O id do recurso deve corresponder ao id da URL.");
            }

            await ApplyDtoAsync(procedure, dto);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ApplyDtoAsync(
            Procedure procedure,
            CreateProcedureDto dto)
        {
            if (dto.ResourceType != "Procedure")
            {
                throw new ArgumentException(
                    "O resourceType deve ser Procedure.");
            }

            if (dto.Status is not
                ("preparation" or
                 "in-progress" or
                 "not-done" or
                 "on-hold" or
                 "stopped" or
                 "completed" or
                 "entered-in-error" or
                 "unknown"))
            {
                throw new ArgumentException(
                    "Status do procedimento inválido.");
            }

            if (dto.Code?.Coding is { Count: > 1 })
            {
                throw new ArgumentException(
                    "O protótipo suporta apenas uma codificação por procedimento.");
            }

            var coding = dto.Code?.Coding?.FirstOrDefault();

            if (dto.Code is not null &&
                string.IsNullOrWhiteSpace(coding?.Code) &&
                string.IsNullOrWhiteSpace(dto.Code.Text))
            {
                throw new ArgumentException(
                    "Informe o código ou o texto do procedimento.");
            }

            if (dto.PerformedPeriod is not null)
            {
                var start = dto.PerformedPeriod.Start;
                var end = dto.PerformedPeriod.End;

                if (!start.HasValue && !end.HasValue)
                {
                    throw new ArgumentException(
                        "Informe o início ou o fim do procedimento.");
                }

                if (start.HasValue &&
                    end.HasValue &&
                    end.Value < start.Value)
                {
                    throw new ArgumentException(
                        "A data final não pode ser anterior à data inicial.");
                }
            }

            var patientId = ExtractReferenceId(
                dto.Subject?.Reference,
                "Patient");

            var patient = await _patientRepository
                .GetByIdAsync(patientId);

            if (patient is null)
            {
                throw new ArgumentException(
                    "Paciente não encontrado.");
            }

            Guid? encounterId = null;

            if (dto.Encounter is not null)
            {
                encounterId = ExtractReferenceId(
                    dto.Encounter.Reference,
                    "Encounter");

                var encounter = await _encounterRepository
                    .GetByIdAsync(encounterId.Value);

                if (encounter is null)
                {
                    throw new ArgumentException(
                        "Atendimento não encontrado.");
                }

                if (encounter.PatientId != patientId)
                {
                    throw new ArgumentException(
                        "O atendimento não pertence ao paciente informado.");
                }
            }

            var conditionIds = dto.ReasonReference?
                .Select(r => ExtractReferenceId(
                    r?.Reference,
                    "Condition"))
                .Distinct()
                .ToList() ?? new List<Guid>();

            var conditions = await _procedureRepository
                .GetReasonConditionsAsync(patientId, conditionIds);

            if (conditions.Count != conditionIds.Count)
            {
                throw new ArgumentException(
                    "Uma ou mais condições não existem ou não pertencem ao paciente.");
            }

            procedure.PatientId = patientId;
            procedure.EncounterId = encounterId;
            procedure.Status = dto.Status;

            procedure.CodeSystem = coding?.System;
            procedure.CodeValue = coding?.Code;
            procedure.CodeDisplay = coding?.Display;
            procedure.CodeText = dto.Code?.Text;

            procedure.PerformedStart = dto.PerformedPeriod?.Start;
            procedure.PerformedEnd = dto.PerformedPeriod?.End;

            var conditionsToRemove = procedure.ReasonConditions
                .Where(c => !conditionIds.Contains(c.Id))
                .ToList();

            foreach (var condition in conditionsToRemove)
            {
                procedure.ReasonConditions.Remove(condition);
            }

            foreach (var condition in conditions)
            {
                if (!procedure.ReasonConditions.Any(
                    c => c.Id == condition.Id))
                {
                    procedure.ReasonConditions.Add(condition);
                }
            }
        }

        private static Guid ExtractReferenceId(
            string? reference,
            string resourceType)
        {
            if (string.IsNullOrWhiteSpace(reference))
            {
                throw new ArgumentException(
                    $"A referência de {resourceType} é obrigatória.");
            }

            var parts = reference.Split('/');

            if (parts.Length != 2 ||
                parts[0] != resourceType ||
                !Guid.TryParseExact(parts[1], "D", out var id) ||
                id == Guid.Empty)
            {
                throw new ArgumentException(
                    $"Referência inválida. Utilize {resourceType}/{{id}}.");
            }

            return id;
        }

        private static ProcedureDto MapToDto(Procedure procedure)
        {
            var hasCoding =
                !string.IsNullOrWhiteSpace(procedure.CodeSystem) ||
                !string.IsNullOrWhiteSpace(procedure.CodeValue) ||
                !string.IsNullOrWhiteSpace(procedure.CodeDisplay);

            var hasCode =
                hasCoding ||
                !string.IsNullOrWhiteSpace(procedure.CodeText);

            var hasPeriod =
                procedure.PerformedStart.HasValue ||
                procedure.PerformedEnd.HasValue;

            return new ProcedureDto
            {
                ResourceType = "Procedure",
                Id = procedure.Id.ToString(),
                Status = procedure.Status,

                Code = hasCode
                    ? new ProcedureCodeableConceptDto
                    {
                        Coding = hasCoding
                            ? new List<ProcedureCodingDto>
                            {
                                new ProcedureCodingDto
                                {
                                    System = procedure.CodeSystem,
                                    Code = procedure.CodeValue,
                                    Display = procedure.CodeDisplay
                                }
                            }
                            : null,

                        Text = procedure.CodeText
                    }
                    : null,

                Subject = new ProcedureReferenceDto
                {
                    Reference = $"Patient/{procedure.PatientId}"
                },

                Encounter = procedure.EncounterId.HasValue
                    ? new ProcedureReferenceDto
                    {
                        Reference =
                            $"Encounter/{procedure.EncounterId.Value}"
                    }
                    : null,

                PerformedPeriod = hasPeriod
                    ? new ProcedurePeriodDto
                    {
                        Start = procedure.PerformedStart,
                        End = procedure.PerformedEnd
                    }
                    : null,

                ReasonReference = procedure.ReasonConditions.Any()
                    ? procedure.ReasonConditions
                        .Select(c => new ProcedureReferenceDto
                        {
                            Reference = $"Condition/{c.Id}"
                        })
                        .ToList()
                    : null
            };
        }
    }
}