using IntegracaoDadosSaude.Application.DTOs.Clinical.Medication;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using static IntegracaoDadosSaude.Application.Services.Clinical.MedicationRules;

namespace IntegracaoDadosSaude.Application.Services.Clinical
{
    public class MedicationAdministrationService: IMedicationAdministrationService
    {
        private readonly IMedicationAdministrationRepository
            _medicationAdministrationRepository;

        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Encounter> _encounterRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MedicationAdministrationService(
            IMedicationAdministrationRepository medicationAdministrationRepository,
            IGenericRepository<Patient> patientRepository,
            IGenericRepository<Encounter> encounterRepository,
            IUnitOfWork unitOfWork)
        {
            _medicationAdministrationRepository =
                medicationAdministrationRepository;

            _patientRepository = patientRepository;
            _encounterRepository = encounterRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MedicationAdministrationDto>>
            GetAllAsync()
        {
            var medications = await _medicationAdministrationRepository
                .GetAllWithDetailsAsync();

            return medications.Select(MapToDto).ToList();
        }

        public async Task<MedicationAdministrationDto?>
            GetByIdAsync(Guid id)
        {
            var medication = await _medicationAdministrationRepository
                .GetByIdWithDetailsAsync(id);

            return medication is null
                ? null
                : MapToDto(medication);
        }

        public async Task<IEnumerable<MedicationAdministrationDto>>
            GetByPatientIdAsync(Guid patientId)
        {
            var medications = await _medicationAdministrationRepository
                .GetByPatientIdAsync(patientId);

            return medications.Select(MapToDto).ToList();
        }

        public async Task<IEnumerable<MedicationAdministrationDto>>
            GetByEncounterIdAsync(Guid encounterId)
        {
            var medications = await _medicationAdministrationRepository
                .GetByEncounterIdAsync(encounterId);

            return medications.Select(MapToDto).ToList();
        }

        public async Task<MedicationAdministrationDto> CreateAsync(
            CreateMedicationAdministrationDto dto)
        {
            var medication = await InsertAsync(
                Guid.NewGuid(),
                dto,
                null);

            return MapToDto(medication);
        }

        public async Task<bool> ImportAsync(
            MedicationAdministrationDto dto,
            IReadOnlyDictionary<string, Guid> references)
        {
            if (dto.ResourceType != "MedicationAdministration")
            {
                throw new ArgumentException(
                    "O resourceType deve ser MedicationAdministration.");
            }

            var id = Id(dto.Id);

            if (await GetByIdAsync(id) is { } existing)
            {
                var incoming = new MedicationAdministration { Id = id };
                await ApplyDtoAsync(incoming, dto, references);
                ImportComparison.EnsureSame(existing, MapToDto(incoming));
                return false;
            }

            await InsertAsync(id, dto, references);

            return true;
        }

        private async Task<MedicationAdministration> InsertAsync(
            Guid id,
            CreateMedicationAdministrationDto dto,
            IReadOnlyDictionary<string, Guid>? references)
        {
            var medication = new MedicationAdministration
            {
                Id = id
            };

            await ApplyDtoAsync(medication, dto, references);

            await _medicationAdministrationRepository.AddAsync(medication);

            await _unitOfWork.SaveChangesAsync();

            return medication;
        }

        public async Task<bool> UpdateAsync(
            Guid id,
            UpdateMedicationAdministrationDto dto)
        {
            if (Id(dto.Id) != id)
            {
                throw new ArgumentException(
                    "O id do recurso deve corresponder ao id da URL.");
            }

            var medication = await _medicationAdministrationRepository
                .GetByIdForUpdateAsync(id);

            if (medication is null)
                return false;

            await ApplyDtoAsync(medication, dto, null);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ApplyDtoAsync(
            MedicationAdministration medication,
            CreateMedicationAdministrationDto dto,
            IReadOnlyDictionary<string, Guid>? references)
        {
            if (dto.ResourceType != "MedicationAdministration")
            {
                throw new ArgumentException(
                    "O resourceType deve ser MedicationAdministration.");
            }

            if (dto.Status is not
                ("in-progress" or
                 "not-done" or
                 "on-hold" or
                 "completed" or
                 "entered-in-error" or
                 "stopped" or
                 "unknown"))
            {
                throw new ArgumentException(
                    "Status da administração inválido.");
            }

            if (dto.EffectiveDateTime == default)
            {
                throw new ArgumentException(
                    "A data da administração é obrigatória.");
            }

            if (dto.ReasonReference is { Count: > 1 })
            {
                throw new ArgumentException(
                    "O protótipo suporta apenas uma condição por administração.");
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
                    "Não é permitido alterar o paciente da administração.");
            }

            Guid? encounterId = null;

            if (dto.Context is not null)
            {
                encounterId = Resolve(
                    dto.Context,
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

            var conditionIds = dto.ReasonReference?
                .Select(r => Resolve(r, "Condition", references))
                .Distinct()
                .ToArray() ?? Array.Empty<Guid>();

            var conditions = await _medicationAdministrationRepository
                .GetReasonsAsync(patientId, conditionIds);

            if (conditions.Count != conditionIds.Length)
            {
                throw new ArgumentException(
                    "A condição não existe ou não pertence ao paciente.");
            }

            medication.PatientId = patientId;
            medication.EncounterId = encounterId;

            medication.Status = dto.Status;

            medication.MedicationCodeSystem = coding?.System;
            medication.MedicationCode = coding?.Code;
            medication.MedicationDisplay = coding?.Display;
            medication.MedicationText = dto.MedicationCodeableConcept.Text;

            medication.EffectiveDateTime = dto.EffectiveDateTime;

            medication.ReasonConditionId = conditions
                .SingleOrDefault()?.Id;
        }

        private static MedicationAdministrationDto MapToDto(
            MedicationAdministration medication)
        {
            return new MedicationAdministrationDto
            {
                ResourceType = "MedicationAdministration",

                Id = medication.Id.ToString(),

                Status = medication.Status,

                MedicationCodeableConcept = Concept(
                    medication.MedicationCodeSystem,
                    medication.MedicationCode,
                    medication.MedicationDisplay,
                    medication.MedicationText),

                Subject = Ref(
                    "Patient",
                    medication.PatientId),

                Context = medication.EncounterId.HasValue
                    ? Ref("Encounter", medication.EncounterId.Value)
                    : null,

                EffectiveDateTime = medication.EffectiveDateTime,

                ReasonReference = medication.ReasonConditionId.HasValue
                    ? new List<MedicationReferenceDto>
                    {
                        Ref(
                            "Condition",
                            medication.ReasonConditionId.Value)
                    }
                    : null
            };
        }
    }
}