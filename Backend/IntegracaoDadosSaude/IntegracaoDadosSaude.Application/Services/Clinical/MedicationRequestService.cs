using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using System.Text.Json;
using static IntegracaoDadosSaude.Application.Services.Clinical.MedicationRules;

namespace IntegracaoDadosSaude.Application.Services.Clinical
{
    public class MedicationRequestService : IMedicationRequestService
    {
        private readonly IMedicationRequestRepository _medicationRequestRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Encounter> _encounterRepository;
        private readonly IGenericRepository<Practitioner> _practitionerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MedicationRequestService(
            IMedicationRequestRepository medicationRequestRepository,
            IGenericRepository<Patient> patientRepository,
            IGenericRepository<Encounter> encounterRepository,
            IGenericRepository<Practitioner> practitionerRepository,
            IUnitOfWork unitOfWork)
        {
            _medicationRequestRepository = medicationRequestRepository;
            _patientRepository = patientRepository;
            _encounterRepository = encounterRepository;
            _practitionerRepository = practitionerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MedicationRequestDto>> GetAllAsync()
        {
            var medications = await _medicationRequestRepository
                .GetAllWithDetailsAsync();

            return medications.Select(MapToDto).ToList();
        }

        public async Task<MedicationRequestDto?> GetByIdAsync(Guid id)
        {
            var medication = await _medicationRequestRepository
                .GetByIdWithDetailsAsync(id);

            return medication is null
                ? null
                : MapToDto(medication);
        }

        public async Task<IEnumerable<MedicationRequestDto>>
            GetByPatientIdAsync(Guid patientId)
        {
            var medications = await _medicationRequestRepository
                .GetByPatientIdAsync(patientId);

            return medications.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<MedicationRequestDto>>
            GetByEncounterIdAsync(Guid encounterId)
        {
            var medications = await _medicationRequestRepository
                .GetByEncounterIdAsync(encounterId);

            return medications.Select(MapToDto).ToList();
        }

        public async Task<MedicationRequestDto> CreateAsync(
            CreateMedicationRequestDto dto)
        {
            var medication = await InsertAsync(
                Guid.NewGuid(),
                dto,
                null);

            return MapToDto(medication);
        }

        public async Task<bool> ImportAsync(
            MedicationRequestDto dto,
            IReadOnlyDictionary<string, Guid> references)
        {
            if (dto.ResourceType != "MedicationRequest")
            {
                throw new ArgumentException(
                    "O resourceType deve ser MedicationRequest.");
            }

            var id = Id(dto.Id);

            if (await GetByIdAsync(id) is { } existing)
            {
                var incoming = new MedicationRequest { Id = id };
                await ApplyDtoAsync(incoming, dto, references);
                ImportComparison.EnsureSame(existing, MapToDto(incoming));
                return false;
            }

            await InsertAsync(id, dto, references);

            return true;
        }

        private async Task<MedicationRequest> InsertAsync(
            Guid id,
            CreateMedicationRequestDto dto,
            IReadOnlyDictionary<string, Guid>? references)
        {
            var medication = new MedicationRequest
            {
                Id = id
            };

            await ApplyDtoAsync(medication, dto, references);

            await _medicationRequestRepository.AddAsync(medication);

            await _unitOfWork.SaveChangesAsync();

            return medication;
        }

        public async Task<bool> UpdateAsync(
            Guid id,
            UpdateMedicationRequestDto dto)
        {
            if (Id(dto.Id) != id)
            {
                throw new ArgumentException(
                    "O id do recurso deve corresponder ao id da URL.");
            }

            var medication = await _medicationRequestRepository
                .GetByIdForUpdateAsync(id);

            if (medication is null)
                return false;

            await ApplyDtoAsync(medication, dto, null);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ApplyDtoAsync(
            MedicationRequest medication,
            CreateMedicationRequestDto dto,
            IReadOnlyDictionary<string, Guid>? references)
        {
            if (dto.ResourceType != "MedicationRequest")
            {
                throw new ArgumentException(
                    "O resourceType deve ser MedicationRequest.");
            }

            if (dto.Status is not
                ("active" or
                 "on-hold" or
                 "cancelled" or
                 "completed" or
                 "entered-in-error" or
                 "stopped" or
                 "draft" or
                 "unknown"))
            {
                throw new ArgumentException(
                    "Status da prescrição inválido.");
            }

            if (dto.Intent is not
                ("proposal" or
                 "plan" or
                 "order" or
                 "original-order" or
                 "reflex-order" or
                 "filler-order" or
                 "instance-order" or
                 "option"))
            {
                throw new ArgumentException(
                    "Intent da prescrição inválido.");
            }

            if (dto.DosageInstruction is { } doses &&
                (doses.Length == 0 ||
                 doses.Any(d =>
                    d.ValueKind != JsonValueKind.Object ||
                    !d.EnumerateObject().Any())))
            {
                throw new ArgumentException(
                    "dosageInstruction deve conter objetos válidos.");
            }

            var coding = Validate(dto.MedicationCodeableConcept);

            var patientId = Resolve(
                dto.Subject,
                "Patient",
                references);

            var patient = await _patientRepository
                .GetByIdAsync(patientId);

            if (patient is null)
            {
                throw new ArgumentException(
                    "Paciente não encontrado.");
            }

            if (medication.PatientId != Guid.Empty &&
                medication.PatientId != patientId)
            {
                throw new ArgumentException(
                    "Não é permitido alterar o paciente da prescrição.");
            }

            Guid? encounterId = null;

            if (dto.Encounter is not null)
            {
                encounterId = Resolve(
                    dto.Encounter,
                    "Encounter",
                    references);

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

            Guid? requesterId = null;

            if (dto.Requester is not null)
            {
                requesterId = Resolve(
                    dto.Requester,
                    "Practitioner",
                    references);

                var practitioner = await _practitionerRepository
                    .GetByIdAsync(requesterId.Value);

                if (practitioner is null)
                {
                    throw new ArgumentException(
                        "Profissional solicitante não encontrado.");
                }
            }

            var conditionIds = dto.ReasonReference?
                .Select(r => Resolve(r, "Condition", references))
                .Distinct()
                .ToArray() ?? Array.Empty<Guid>();

            var conditions = await _medicationRequestRepository
                .GetReasonsAsync(patientId, conditionIds);

            if (conditions.Count != conditionIds.Length)
            {
                throw new ArgumentException(
                    "Uma ou mais condições não existem ou não pertencem ao paciente.");
            }

            medication.PatientId = patientId;
            medication.EncounterId = encounterId;
            medication.RequesterPractitionerId = requesterId;

            medication.Status = dto.Status;
            medication.Intent = dto.Intent;

            medication.MedicationCodeSystem = coding?.System;
            medication.MedicationCode = coding?.Code;
            medication.MedicationDisplay = coding?.Display;
            medication.MedicationText = dto.MedicationCodeableConcept.Text;

            medication.AuthoredOn = dto.AuthoredOn;

            medication.DosageInstructionJson =
                dto.DosageInstruction is null
                    ? null
                    : JsonSerializer.Serialize(dto.DosageInstruction);

            var conditionsToRemove = medication.ReasonConditions
                .Where(c => !conditionIds.Contains(c.Id))
                .ToList();

            foreach (var condition in conditionsToRemove)
            {
                medication.ReasonConditions.Remove(condition);
            }

            foreach (var condition in conditions)
            {
                if (!medication.ReasonConditions.Any(
                    c => c.Id == condition.Id))
                {
                    medication.ReasonConditions.Add(condition);
                }
            }
        }

        private static MedicationRequestDto MapToDto(
            MedicationRequest medication)
        {
            return new MedicationRequestDto
            {
                ResourceType = "MedicationRequest",

                Id = medication.Id.ToString(),

                Status = medication.Status,

                Intent = medication.Intent,

                MedicationCodeableConcept = Concept(
                    medication.MedicationCodeSystem,
                    medication.MedicationCode,
                    medication.MedicationDisplay,
                    medication.MedicationText),

                Subject = Ref(
                    "Patient",
                    medication.PatientId),

                Encounter = medication.EncounterId.HasValue
                    ? Ref("Encounter", medication.EncounterId.Value)
                    : null,

                Requester = medication.RequesterPractitionerId.HasValue
                    ? Ref(
                        "Practitioner",
                        medication.RequesterPractitionerId.Value)
                    : null,

                AuthoredOn = medication.AuthoredOn,

                DosageInstruction =
                    string.IsNullOrWhiteSpace(
                        medication.DosageInstructionJson)
                    ? null
                    : JsonSerializer.Deserialize<JsonElement[]>(
                        medication.DosageInstructionJson),

                ReasonReference = medication.ReasonConditions.Any()
                    ? medication.ReasonConditions
                        .OrderBy(c => c.Id)
                        .Select(c => Ref("Condition", c.Id))
                        .ToList()
                    : null
            };
        }
    }
}