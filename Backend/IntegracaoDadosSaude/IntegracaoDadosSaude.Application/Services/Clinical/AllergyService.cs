
using IntegracaoDadosSaude.Application.DTOs.Clinical.Allergy;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;

namespace IntegracaoDadosSaude.Application.Services.Clinical
{
    public class AllergyService : IAllergyService
    {
        private readonly IAllergyIntoleranceRepository _repository;
        private readonly IGenericRepository<Patient> _patients;
        private readonly IUnitOfWork _unitOfWork;

        public AllergyService(
            IAllergyIntoleranceRepository repository,
            IGenericRepository<Patient> patients,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _patients = patients;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<AllergyIntoleranceDto>> GetAllAsync()
        {
            var allergies = await _repository.GetAllAsync();

            return allergies.Select(ToDto).ToList();
        }

        public async Task<IEnumerable<AllergyIntoleranceDto>>
            GetByPatientIdAsync(Guid patientId)
        {
            var allergies =
                await _repository.GetByPatientIdAsync(patientId);

            return allergies.Select(ToDto).ToList();
        }

        public async Task<AllergyIntoleranceDto?> GetByIdAsync(Guid id)
        {
            var allergy = await _repository.GetByIdAsync(id);

            return allergy is null ? null : ToDto(allergy);
        }

        public async Task<AllergyIntoleranceDto> CreateAsync(CreateAllergyIntoleranceDto dto) =>
            await SaveNewAsync(dto, null) ?? throw new InvalidOperationException();

        public async Task<bool> ImportAsync(Guid id, CreateAllergyIntoleranceDto dto) =>
            await SaveNewAsync(dto, id) is not null;

        // Somente a importação pode fornecer o ID. A API continua gerando um novo.
        private async Task<AllergyIntoleranceDto?> SaveNewAsync(CreateAllergyIntoleranceDto dto, Guid? sourceId)
        {
            if (sourceId == Guid.Empty) throw new ArgumentException("ID de origem vazio.");
            var id = sourceId ?? Guid.NewGuid();
            ValidateDto(dto);

            var patientId = ReadPatientReference(
                dto.Patient.Reference);

            if (await _patients.GetByIdAsync(patientId) is null)
                throw new ArgumentException(
                    "O paciente informado não existe.");

            var allergy = new AllergyIntolerance
            {
                Id = id,
                PatientId = patientId
            };

            ApplyFields(allergy, dto);

            if (sourceId.HasValue && await GetByIdAsync(id) is { } existing)
            {
                ImportComparison.EnsureSame(existing, ToDto(allergy));
                return null;
            }

            await _repository.AddAsync(allergy);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(allergy);
        }

        public async Task<bool> UpdateAsync(
            Guid id, UpdateAllergyDto dto)
        {
            ValidateDto(dto);

            if (dto.Id is not null &&
                (!Guid.TryParse(dto.Id, out var bodyId) ||
                 bodyId != id))
            {
                throw new ArgumentException(
                    "O ID do JSON deve corresponder ao ID da URL.");
            }

            var allergy = await _repository.GetByIdAsync(id);

            if (allergy is null)
                return false;

            var patientId = ReadPatientReference(
                dto.Patient.Reference);

            if (allergy.PatientId != patientId)
            {
                throw new ArgumentException(
                    "Não é permitido transferir a alergia " +
                    "para outro paciente.");
            }

            ApplyFields(allergy, dto);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static Guid ReadPatientReference(string? reference)
        {
            var parts = (reference ?? "").Split('/');

            if (parts.Length != 2 ||
                parts[0] != "Patient" ||
                !Guid.TryParse(parts[1], out var id))
            {
                throw new ArgumentException(
                    "Referência inválida. Use Patient/GUID.");
            }

            return id;
        }

        private static AllergyCodingDto? SingleCoding(
            AllergyCodeableConceptDto? concept,
            string field,
            bool allowText = true)
        {
            if (concept is null)
                return null;

            if (concept.Coding?.Count > 1)
            {
                throw new ArgumentException(
                    $"{field} aceita apenas uma codificação " +
                    "neste protótipo.");
            }

            if (!allowText &&
                !string.IsNullOrWhiteSpace(concept.Text))
            {
                throw new ArgumentException(
                    $"{field}.text não é armazenado " +
                    "pelo modelo atual.");
            }

            var coding = concept.Coding?.FirstOrDefault();

            if (!allowText &&
                string.IsNullOrWhiteSpace(coding?.Code))
            {
                throw new ArgumentException(
                    $"{field}.coding.code é obrigatório.");
            }

            return coding;
        }

        private static void ValidateDto(
            CreateAllergyIntoleranceDto dto)
        {
            if (dto.ResourceType != "AllergyIntolerance")
            {
                throw new ArgumentException(
                    "O resourceType deve ser AllergyIntolerance.");
            }

            ReadPatientReference(dto.Patient?.Reference);

            SingleCoding(
                dto.ClinicalStatus,
                "clinicalStatus",
                allowText: false);

            var verification = SingleCoding(
                dto.VerificationStatus,
                "verificationStatus",
                allowText: false);

            SingleCoding(dto.Code, "code");

            // Regras do FHIR R4 para status clínico.
            bool enteredInError =
                verification?.Code == "entered-in-error";

            if (enteredInError && dto.ClinicalStatus is not null)
            {
                throw new ArgumentException(
                    "clinicalStatus deve estar ausente quando " +
                    "verificationStatus é entered-in-error.");
            }

            if (!enteredInError && dto.ClinicalStatus is null)
            {
                throw new ArgumentException(
                    "clinicalStatus é obrigatório quando a alergia " +
                    "não está marcada como entered-in-error.");
            }

            if (dto.Type is not null &&
                dto.Type != "allergy" &&
                dto.Type != "intolerance")
            {
                throw new ArgumentException(
                    "type deve ser allergy ou intolerance.");
            }

            if (dto.Criticality is not null &&
                dto.Criticality != "low" &&
                dto.Criticality != "high" &&
                dto.Criticality != "unable-to-assess")
            {
                throw new ArgumentException(
                    "Valor inválido para criticality.");
            }

            var validCategories = new[]
            {
                "food", "medication", "environment", "biologic"
            };

            if (dto.Category is not null &&
                dto.Category.Any(c =>
                    !validCategories.Contains(c)))
            {
                throw new ArgumentException(
                    "Categoria de alergia inválida.");
            }
        }

        private static void ApplyFields(
            AllergyIntolerance entity,
            CreateAllergyIntoleranceDto dto)
        {
            var clinical = SingleCoding(
                dto.ClinicalStatus, "clinicalStatus", false);

            var verification = SingleCoding(
                dto.VerificationStatus, "verificationStatus", false);

            var code = SingleCoding(dto.Code, "code");

            entity.ClinicalStatusSystem = clinical?.System;
            entity.ClinicalStatusCode = clinical?.Code;

            entity.VerificationStatusSystem = verification?.System;
            entity.VerificationStatusCode = verification?.Code;

            entity.Type = dto.Type;
            entity.Category = dto.Category?.ToList() ?? new();
            entity.Criticality = dto.Criticality;

            entity.CodeSystem = code?.System;
            entity.CodeValue = code?.Code;
            entity.CodeDisplay = code?.Display;
            entity.CodeText = dto.Code?.Text;

            entity.RecordedDate = dto.RecordedDate;
        }

        private static AllergyCodeableConceptDto? ToConcept(
            string? system,
            string? code,
            string? display,
            string? text = null)
        {
            if (system is null &&
                code is null &&
                display is null &&
                text is null)
            {
                return null;
            }

            var result = new AllergyCodeableConceptDto
            {
                Text = text
            };

            if (system is not null ||
                code is not null ||
                display is not null)
            {
                result.Coding.Add(new AllergyCodingDto
                {
                    System = system,
                    Code = code,
                    Display = display
                });
            }

            return result;
        }

        private static AllergyIntoleranceDto ToDto(
            AllergyIntolerance allergy)
        {
            return new AllergyIntoleranceDto
            {
                ResourceType = "AllergyIntolerance",
                Id = allergy.Id.ToString(),

                Patient = new AllergyReferenceDto
                {
                    Reference = $"Patient/{allergy.PatientId}"
                },

                ClinicalStatus = ToConcept(
                    allergy.ClinicalStatusSystem,
                    allergy.ClinicalStatusCode,
                    null),

                VerificationStatus = ToConcept(
                    allergy.VerificationStatusSystem,
                    allergy.VerificationStatusCode,
                    null),

                Type = allergy.Type,
                Category = allergy.Category.ToList(),
                Criticality = allergy.Criticality,

                Code = ToConcept(
                    allergy.CodeSystem,
                    allergy.CodeValue,
                    allergy.CodeDisplay,
                    allergy.CodeText),

                RecordedDate = allergy.RecordedDate
            };
        }
    }
}
