using IntegracaoDadosSaude.Application.DTOs.Clinical.Immunization;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;

namespace IntegracaoDadosSaude.Application.Services.Clinical
{
    public class ImmunizationService : IImmunizationService
    {
        private readonly IImmunizationRepository _immunizationRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Encounter> _encounterRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ImmunizationService(
            IImmunizationRepository immunizationRepository,
            IGenericRepository<Patient> patientRepository,
            IGenericRepository<Encounter> encounterRepository,
            IUnitOfWork unitOfWork)
        {
            _immunizationRepository = immunizationRepository;
            _patientRepository = patientRepository;
            _encounterRepository = encounterRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ImmunizationDto>> GetAllAsync()
        {
            var immunizations = await _immunizationRepository.GetAllAsync();

            return immunizations
                .OrderByDescending(i => i.OccurrenceDateTime)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<ImmunizationDto?> GetByIdAsync(Guid id)
        {
            var immunization = await _immunizationRepository.GetByIdAsync(id);

            return immunization is null
                ? null
                : MapToDto(immunization);
        }

        public async Task<IEnumerable<ImmunizationDto>>
            GetByPatientIdAsync(Guid patientId)
        {
            var immunizations = await _immunizationRepository
                .GetByPatientIdAsync(patientId);

            return immunizations.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<ImmunizationDto>>
            GetByEncounterIdAsync(Guid encounterId)
        {
            var immunizations = await _immunizationRepository
                .GetByEncounterIdAsync(encounterId);

            return immunizations.Select(MapToDto).ToList();
        }

        public async Task<ImmunizationDto> CreateAsync(CreateImmunizationDto dto) =>
            await SaveNewAsync(dto, null) ?? throw new InvalidOperationException();

        public async Task<bool> ImportAsync(Guid id, CreateImmunizationDto dto) =>
            await SaveNewAsync(dto, id) is not null;

        // Somente a importação pode fornecer o ID. A API continua gerando um novo.
        private async Task<ImmunizationDto?> SaveNewAsync(CreateImmunizationDto dto, Guid? sourceId)
        {
            if (sourceId == Guid.Empty) throw new ArgumentException("ID de origem vazio.");
            var id = sourceId ?? Guid.NewGuid();
            var immunization = new Immunization
            {
                Id = id
            };

            await ApplyDtoAsync(immunization, dto);

            if (sourceId.HasValue && await GetByIdAsync(id) is { } existing)
            {
                ImportComparison.EnsureSame(existing, MapToDto(immunization));
                return null;
            }

            await _immunizationRepository.AddAsync(immunization);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(immunization);
        }

        public async Task<bool> UpdateAsync(
            Guid id,
            UpdateImmunizationDto dto)
        {
            var immunization = await _immunizationRepository
                .GetByIdAsync(id);

            if (immunization is null)
                return false;

            if (!Guid.TryParse(dto.Id, out var resourceId) ||
                resourceId != id)
            {
                throw new ArgumentException(
                    "O id do recurso deve corresponder ao id da URL.");
            }

            await ApplyDtoAsync(immunization, dto);

            _immunizationRepository.Update(immunization);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ApplyDtoAsync(
            Immunization immunization,
            CreateImmunizationDto dto)
        {
            if (dto.ResourceType != "Immunization")
            {
                throw new ArgumentException(
                    "O resourceType deve ser Immunization.");
            }

            if (dto.Status is not
                ("completed" or "entered-in-error" or "not-done"))
            {
                throw new ArgumentException(
                    "Status de imunização inválido.");
            }

            if (dto.VaccineCode is null)
            {
                throw new ArgumentException(
                    "O vaccineCode é obrigatório.");
            }

            if (dto.VaccineCode.Coding is { Count: > 1 })
            {
                throw new ArgumentException(
                    "O protótipo suporta apenas uma codificação por vacina.");
            }

            var coding = dto.VaccineCode.Coding?.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(coding?.Code) &&
                string.IsNullOrWhiteSpace(dto.VaccineCode.Text))
            {
                throw new ArgumentException(
                    "Informe o código ou o texto da vacina.");
            }

            if (dto.OccurrenceDateTime == default)
            {
                throw new ArgumentException(
                    "A data de ocorrência é obrigatória.");
            }

            var patientId = ExtractReferenceId(
                dto.Patient?.Reference,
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

            immunization.PatientId = patientId;
            immunization.EncounterId = encounterId;
            immunization.Status = dto.Status;

            immunization.VaccineCodeSystem = coding?.System;
            immunization.VaccineCodeValue = coding?.Code;
            immunization.VaccineCodeDisplay = coding?.Display;
            immunization.VaccineCodeText = dto.VaccineCode.Text;

            immunization.OccurrenceDateTime = dto.OccurrenceDateTime;
            immunization.PrimarySource = dto.PrimarySource;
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

        private static ImmunizationDto MapToDto(
            Immunization immunization)
        {
            var hasCoding =
                !string.IsNullOrWhiteSpace(immunization.VaccineCodeSystem) ||
                !string.IsNullOrWhiteSpace(immunization.VaccineCodeValue) ||
                !string.IsNullOrWhiteSpace(immunization.VaccineCodeDisplay);

            return new ImmunizationDto
            {
                ResourceType = "Immunization",
                Id = immunization.Id.ToString(),
                Status = immunization.Status,

                VaccineCode = new ImmunizationCodeableConceptDto
                {
                    Coding = hasCoding
                        ? new List<ImmunizationCodingDto>
                        {
                            new ImmunizationCodingDto
                            {
                                System = immunization.VaccineCodeSystem,
                                Code = immunization.VaccineCodeValue,
                                Display = immunization.VaccineCodeDisplay
                            }
                        }
                        : null,

                    Text = immunization.VaccineCodeText
                },

                Patient = new ImmunizationReferenceDto
                {
                    Reference = $"Patient/{immunization.PatientId}"
                },

                Encounter = immunization.EncounterId.HasValue
                    ? new ImmunizationReferenceDto
                    {
                        Reference =
                            $"Encounter/{immunization.EncounterId.Value}"
                    }
                    : null,

                OccurrenceDateTime = immunization.OccurrenceDateTime,
                PrimarySource = immunization.PrimarySource
            };
        }
    }
}