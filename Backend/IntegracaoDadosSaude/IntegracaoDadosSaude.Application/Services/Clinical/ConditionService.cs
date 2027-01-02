using FluentValidation;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Condition;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using ConditionEntity = IntegracaoDadosSaude.Domain.Entities.Clinical.Condition;

namespace IntegracaoDadosSaude.Application.Services.Clinical
{
    public class ConditionService : IConditionService
    {
        private readonly IConditionRepository _repository;
        private readonly IGenericRepository<Patient> _patients;
        private readonly IGenericRepository<Encounter> _encounters;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IValidator<CreateConditionDto> _validator;

        public ConditionService(
            IValidator<CreateConditionDto> validator,
            IConditionRepository repository,
            IGenericRepository<Patient> patients,
            IGenericRepository<Encounter> encounters,
            IUnitOfWork unitOfWork)
        {
            _validator = validator;
            _repository = repository;
            _patients = patients;
            _encounters = encounters;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ConditionDto>> GetAllAsync()
        {
            var conditions = await _repository.GetAllAsync();
            return conditions.Select(ToDto).ToList();
        }

        public async Task<ConditionDto?> GetByIdAsync(Guid id)
        {
            var condition = await _repository.GetByIdAsync(id);
            return condition is null ? null : ToDto(condition);
        }

        public async Task<IEnumerable<ConditionDto>> GetByPatientIdAsync(
            Guid patientId)
        {
            var conditions = await _repository.GetByPatientIdAsync(patientId);
            return conditions.Select(ToDto).ToList();
        }

        public async Task<IEnumerable<ConditionDto>> GetByEncounterIdAsync(
            Guid encounterId)
        {
            var conditions = await _repository.GetByEncounterIdAsync(encounterId);
            return conditions.Select(ToDto).ToList();
        }

        public async Task<ConditionDto> CreateAsync(CreateConditionDto dto) =>
            await SaveNewAsync(dto, null) ?? throw new InvalidOperationException();

        public async Task<bool> ImportAsync(Guid id, CreateConditionDto dto) =>
            await SaveNewAsync(dto, id) is not null;

        // Somente a importação pode fornecer o ID. A API continua gerando um novo.
        private async Task<ConditionDto?> SaveNewAsync(CreateConditionDto dto, Guid? sourceId)
        {
            await _validator.ValidateAndThrowAsync(dto);
            if (sourceId == Guid.Empty) throw new ArgumentException("ID de origem vazio.");
            var id = sourceId ?? Guid.NewGuid();
            ValidateDto(dto);

            var condition = MapCondition(dto, id);

            await ValidateReferencesAsync(condition);

            if (sourceId.HasValue && await GetByIdAsync(id) is { } existing)
            {
                ImportComparison.EnsureSame(existing, ToDto(condition));
                return null;
            }

            await _repository.AddAsync(condition);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(condition);
        }

        public async Task<bool> UpdateAsync(
            Guid id, UpdateConditionDto dto)
        {
            await _validator.ValidateAndThrowAsync(dto);
            ValidateDto(dto);

            if (dto.Id is not null &&
                (!Guid.TryParse(dto.Id, out var bodyId) || bodyId != id))
            {
                throw new ArgumentException(
                    "O ID do JSON deve corresponder ao ID da URL.");
            }

            var existing = await _repository.GetByIdAsync(id);

            if (existing is null)
                return false;

            var updated = MapCondition(dto, id);

            if (existing.PatientId != updated.PatientId)
            {
                throw new ArgumentException(
                    "Não é permitido transferir a condição " +
                    "para outro paciente.");
            }

            await ValidateReferencesAsync(updated);

            existing.EncounterId = updated.EncounterId;
            existing.ClinicalStatusSystem = updated.ClinicalStatusSystem;
            existing.ClinicalStatusCode = updated.ClinicalStatusCode;
            existing.VerificationStatusSystem = updated.VerificationStatusSystem;
            existing.VerificationStatusCode = updated.VerificationStatusCode;
            existing.CodeSystem = updated.CodeSystem;
            existing.CodeValue = updated.CodeValue;
            existing.CodeDisplay = updated.CodeDisplay;
            existing.CodeText = updated.CodeText;
            existing.OnsetDateTime = updated.OnsetDateTime;
            existing.AbatementDateTime = updated.AbatementDateTime;
            existing.RecordedDate = updated.RecordedDate;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ValidateReferencesAsync(
            ConditionEntity condition)
        {
            var patient = await _patients.GetByIdAsync(
                condition.PatientId);

            if (patient is null)
                throw new ArgumentException(
                    "O paciente informado não existe.");

            if (condition.EncounterId is Guid encounterId)
            {
                var encounter = await _encounters.GetByIdAsync(encounterId);

                if (encounter is null)
                    throw new ArgumentException(
                        "O atendimento informado não existe.");

                if (encounter.PatientId != condition.PatientId)
                    throw new ArgumentException(
                        "O atendimento pertence a outro paciente.");
            }
        }

        private static Guid ReadReference(
            string? reference, string resourceType)
        {
            var prefix = resourceType + "/";

            if (reference is null ||
                !reference.StartsWith(prefix, StringComparison.Ordinal) ||
                !Guid.TryParse(reference[prefix.Length..], out var id))
            {
                throw new ArgumentException(
                    $"Referência inválida. Use {resourceType}/GUID.");
            }

            return id;
        }

        private static ConditionCodingDto? SingleCoding(
            ConditionCodeableConceptDto? concept,
            string field,
            bool statusOnly = false)
        {
            if (concept is null)
                return null;

            if (concept.Coding?.Count > 1)
                throw new ArgumentException(
                    $"{field} aceita apenas uma codificação neste protótipo.");

            var coding = concept.Coding?.FirstOrDefault();

            if (statusOnly)
            {
                if (coding is null ||
                    string.IsNullOrWhiteSpace(coding.Code))
                {
                    throw new ArgumentException(
                        $"{field}.coding.code é obrigatório.");
                }

                if (!string.IsNullOrWhiteSpace(coding.Display) ||
                    !string.IsNullOrWhiteSpace(concept.Text))
                {
                    throw new ArgumentException(
                        $"{field} não armazena display ou text " +
                        "no modelo atual.");
                }
            }

            return coding;
        }

        private static void ValidateDto(CreateConditionDto dto)
        {
            ReadReference(dto.Subject?.Reference, "Patient");

            if (dto.Encounter is not null)
                ReadReference(dto.Encounter.Reference, "Encounter");

            var clinical = SingleCoding(
                dto.ClinicalStatus, "clinicalStatus", true);

            var verification = SingleCoding(
                dto.VerificationStatus, "verificationStatus", true);

            SingleCoding(dto.Code, "code");

            if (verification?.Code == "entered-in-error" &&
                dto.ClinicalStatus is not null)
            {
                throw new ArgumentException(
                    "clinicalStatus deve estar ausente " +
                    "quando verificationStatus é entered-in-error.");
            }

            if (dto.AbatementDateTime is not null &&
                clinical?.Code != "inactive" &&
                clinical?.Code != "resolved" &&
                clinical?.Code != "remission")
            {
                throw new ArgumentException(
                    "Com abatementDateTime informado, clinicalStatus " +
                    "deve ser inactive, resolved ou remission.");
            }
        }

        private static ConditionEntity MapCondition(
            CreateConditionDto dto, Guid id)
        {
            var clinical = SingleCoding(
                dto.ClinicalStatus, "clinicalStatus", true);

            var verification = SingleCoding(
                dto.VerificationStatus, "verificationStatus", true);

            var code = SingleCoding(dto.Code, "code");

            Guid? encounterId = dto.Encounter is null
                ? null
                : ReadReference(dto.Encounter.Reference, "Encounter");

            return new ConditionEntity
            {
                Id = id,
                PatientId = ReadReference(
                    dto.Subject?.Reference, "Patient"),

                EncounterId = encounterId,

                ClinicalStatusSystem = clinical?.System,
                ClinicalStatusCode = clinical?.Code,

                VerificationStatusSystem = verification?.System,
                VerificationStatusCode = verification?.Code,

                CodeSystem = code?.System,
                CodeValue = code?.Code,
                CodeDisplay = code?.Display,
                CodeText = dto.Code?.Text,

                OnsetDateTime = dto.OnsetDateTime,
                AbatementDateTime = dto.AbatementDateTime,
                RecordedDate = dto.RecordedDate
            };
        }

        private static ConditionCodeableConceptDto? ToConcept(
            string? system,
            string? code,
            string? display = null,
            string? text = null)
        {
            if (system is null && code is null &&
                display is null && text is null)
                return null;

            var concept = new ConditionCodeableConceptDto
            {
                Text = text
            };

            if (system is not null ||
                code is not null ||
                display is not null)
            {
                concept.Coding.Add(new ConditionCodingDto
                {
                    System = system,
                    Code = code,
                    Display = display
                });
            }

            return concept;
        }

        private static ConditionDto ToDto(ConditionEntity c)
        {
            return new ConditionDto
            {
                ResourceType = "Condition",
                Id = c.Id.ToString(),

                Subject = new ConditionReferenceDto
                {
                    Reference = $"Patient/{c.PatientId}"
                },

                Encounter = c.EncounterId is Guid encounterId
                    ? new ConditionReferenceDto
                    {
                        Reference = $"Encounter/{encounterId}"
                    }
                    : null,

                ClinicalStatus = ToConcept(
                    c.ClinicalStatusSystem, c.ClinicalStatusCode),

                VerificationStatus = ToConcept(
                    c.VerificationStatusSystem, c.VerificationStatusCode),

                Code = ToConcept(
                    c.CodeSystem, c.CodeValue,
                    c.CodeDisplay, c.CodeText),

                OnsetDateTime = c.OnsetDateTime,
                AbatementDateTime = c.AbatementDateTime,
                RecordedDate = c.RecordedDate
            };
        }
    }
}
