
using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;

namespace IntegracaoDadosSaude.Application.Services.Clinical
{
    public class ObservationService : IObservationService
    {
        private readonly IObservationRepository _repository;
        private readonly IGenericRepository<Patient> _patients;
        private readonly IGenericRepository<Encounter> _encounters;
        private readonly IUnitOfWork _unitOfWork;

        public ObservationService(
            IObservationRepository repository,
            IGenericRepository<Patient> patients,
            IGenericRepository<Encounter> encounters,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _patients = patients;
            _encounters = encounters;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ObservationDto>> GetAllAsync()
        {
            var observations =
                await _repository.GetAllWithDetailsAsync();

            return observations.Select(ToDto).ToList();
        }

        public async Task<ObservationDto?> GetByIdAsync(Guid id)
        {
            var observation =
                await _repository.GetByIdWithDetailsAsync(id);

            return observation is null ? null : ToDto(observation);
        }

        public async Task<IEnumerable<ObservationDto>> GetByPatientIdAsync(
            Guid patientId)
        {
            var observations =
                await _repository.GetByPatientIdAsync(patientId);

            return observations.Select(ToDto).ToList();
        }

        public async Task<IEnumerable<ObservationDto>> GetByEncounterIdAsync(
            Guid encounterId)
        {
            var observations =
                await _repository.GetByEncounterIdAsync(encounterId);

            return observations.Select(ToDto).ToList();
        }

        public async Task<ObservationDto> CreateAsync(
            CreateObservationDto dto)
        {
            ValidateDto(dto);

            var observation = MapObservation(dto, Guid.NewGuid());

            await ValidateReferencesAsync(observation);

            await _repository.AddAsync(observation);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(observation);
        }

        public async Task<bool> UpdateAsync(
            Guid id, UpdateObservationDto dto)
        {
            ValidateDto(dto);

            if (dto.Id is not null &&
                (!Guid.TryParse(dto.Id, out var bodyId) ||
                 bodyId != id))
            {
                throw new ArgumentException(
                    "O ID do JSON deve corresponder ao ID da URL.");
            }

            var existing =
                await _repository.GetByIdWithDetailsAsync(id);

            if (existing is null)
                return false;

            var updated = MapObservation(dto, id);

            if (existing.PatientId != updated.PatientId)
                throw new ArgumentException(
                    "Não é permitido transferir uma observação " +
                    "para outro paciente.");

            await ValidateReferencesAsync(updated);

            CopyFields(existing, updated);

            _repository.ReplaceComponents(
                existing,
                updated.Components.ToList());

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task ValidateReferencesAsync(Observation observation)
        {
            var patient =
                await _patients.GetByIdAsync(observation.PatientId);

            if (patient is null)
                throw new ArgumentException(
                    "O paciente informado não existe.");

            if (observation.EncounterId is Guid encounterId)
            {
                var encounter =
                    await _encounters.GetByIdAsync(encounterId);

                if (encounter is null)
                    throw new ArgumentException(
                        "O atendimento informado não existe.");

                if (encounter.PatientId != observation.PatientId)
                    throw new ArgumentException(
                        "O atendimento pertence a outro paciente.");
            }
        }

        private static Guid ReadReference(
            string? reference, string resourceType)
        {
            var parts = (reference ?? "").Split('/');

            if (parts.Length != 2 ||
                parts[0] != resourceType ||
                !Guid.TryParse(parts[1], out var id))
            {
                throw new ArgumentException(
                    $"Referência inválida. Use {resourceType}/GUID.");
            }

            return id;
        }

        private static ObservationCodingDto? OnlyCoding(
            ObservationCodeableConceptDto? concept,
            string field,
            bool required = false)
        {
            if (concept is null)
            {
                if (required)
                    throw new ArgumentException(
                        $"O campo {field} é obrigatório.");

                return null;
            }

            if (concept.Coding?.Count > 1)
                throw new ArgumentException(
                    $"O campo {field} aceita apenas uma codificação " +
                    "neste protótipo.");

            var coding = concept.Coding?.FirstOrDefault();

            if (required &&
                string.IsNullOrWhiteSpace(coding?.Code) &&
                string.IsNullOrWhiteSpace(concept.Text))
            {
                throw new ArgumentException(
                    $"Informe um código ou texto para {field}.");
            }

            return coding;
        }

        private static void ValidateDto(CreateObservationDto dto)
        {
            if (dto.ResourceType != "Observation")
                throw new ArgumentException(
                    "O resourceType deve ser Observation.");

            if (string.IsNullOrWhiteSpace(dto.Status))
                throw new ArgumentException(
                    "O status é obrigatório.");

            OnlyCoding(dto.Code, "code", required: true);

            if (dto.Category?.Count > 1)
                throw new ArgumentException(
                    "O modelo atual admite apenas uma categoria.");

            var category = dto.Category?.FirstOrDefault();

            if (category is not null)
            {
                OnlyCoding(category, "category");

                if (!string.IsNullOrWhiteSpace(category.Text))
                    throw new ArgumentException(
                        "O modelo atual não armazena category.text.");
            }

            if (dto.ValueCodeableConcept is not null)
                OnlyCoding(
                    dto.ValueCodeableConcept,
                    "valueCodeableConcept");

            int values =
                (dto.ValueQuantity is not null ? 1 : 0) +
                (dto.ValueCodeableConcept is not null ? 1 : 0) +
                (dto.ValueString is not null ? 1 : 0);

            if (values > 1)
                throw new ArgumentException(
                    "Informe apenas um tipo de valor: " +
                    "valueQuantity, valueCodeableConcept ou valueString.");

            foreach (var component in dto.Component ??
                new List<ObservationComponentDto>())
            {
                if (component is null)
                    throw new ArgumentException(
                        "Um componente não pode ser nulo.");

                OnlyCoding(component.Code, "component.code",
                    required: true);
            }
        }

        private static Observation MapObservation(
            CreateObservationDto dto, Guid id)
        {
            var code = OnlyCoding(dto.Code, "code", required: true);

            var category = dto.Category?.FirstOrDefault();
            var categoryCoding = OnlyCoding(category, "category");

            var valueConcept = OnlyCoding(
                dto.ValueCodeableConcept, "valueCodeableConcept");

            Guid? encounterId = null;

            if (dto.Encounter is not null)
            {
                encounterId = ReadReference(
                    dto.Encounter.Reference, "Encounter");
            }

            var observation = new Observation
            {
                Id = id,
                PatientId = ReadReference(
                    dto.Subject?.Reference, "Patient"),

                EncounterId = encounterId,
                Status = dto.Status,

                CategorySystem = categoryCoding?.System,
                CategoryCode = categoryCoding?.Code,
                CategoryDisplay = categoryCoding?.Display,

                CodeSystem = code?.System,
                CodeValue = code?.Code,
                CodeDisplay = code?.Display,
                CodeText = dto.Code.Text,

                QuantityValue = dto.ValueQuantity?.Value,
                QuantityUnit = dto.ValueQuantity?.Unit,
                QuantitySystem = dto.ValueQuantity?.System,
                QuantityCode = dto.ValueQuantity?.Code,

                ValueConceptSystem = valueConcept?.System,
                ValueConceptCode = valueConcept?.Code,
                ValueConceptDisplay = valueConcept?.Display,
                ValueConceptText = dto.ValueCodeableConcept?.Text,

                ValueString = dto.ValueString,
                EffectiveDateTime = dto.EffectiveDateTime,
                Issued = dto.Issued
            };

            foreach (var component in dto.Component ??
                new List<ObservationComponentDto>())
            {
                var componentCode = OnlyCoding(
                    component.Code, "component.code", required: true);

                observation.Components.Add(new ObservationComponent
                {
                    Id = Guid.NewGuid(),
                    ObservationId = id,

                    CodeSystem = componentCode?.System,
                    CodeValue = componentCode?.Code,
                    CodeDisplay = componentCode?.Display,
                    CodeText = component.Code.Text,

                    QuantityValue = component.ValueQuantity?.Value,
                    QuantityUnit = component.ValueQuantity?.Unit,
                    QuantitySystem = component.ValueQuantity?.System,
                    QuantityCode = component.ValueQuantity?.Code
                });
            }

            return observation;
        }

        private static void CopyFields(
            Observation target, Observation source)
        {
            target.EncounterId = source.EncounterId;
            target.Status = source.Status;

            target.CategorySystem = source.CategorySystem;
            target.CategoryCode = source.CategoryCode;
            target.CategoryDisplay = source.CategoryDisplay;

            target.CodeSystem = source.CodeSystem;
            target.CodeValue = source.CodeValue;
            target.CodeDisplay = source.CodeDisplay;
            target.CodeText = source.CodeText;

            target.QuantityValue = source.QuantityValue;
            target.QuantityUnit = source.QuantityUnit;
            target.QuantitySystem = source.QuantitySystem;
            target.QuantityCode = source.QuantityCode;

            target.ValueConceptSystem = source.ValueConceptSystem;
            target.ValueConceptCode = source.ValueConceptCode;
            target.ValueConceptDisplay = source.ValueConceptDisplay;
            target.ValueConceptText = source.ValueConceptText;

            target.ValueString = source.ValueString;
            target.EffectiveDateTime = source.EffectiveDateTime;
            target.Issued = source.Issued;
        }

        private static ObservationCodeableConceptDto ToConcept(
            string? system,
            string? code,
            string? display,
            string? text)
        {
            var result = new ObservationCodeableConceptDto
            {
                Text = text
            };

            if (system is not null ||
                code is not null ||
                display is not null)
            {
                result.Coding.Add(new ObservationCodingDto
                {
                    System = system,
                    Code = code,
                    Display = display
                });
            }

            return result;
        }

        private static ObservationQuantityDto? ToQuantity(
            decimal? value,
            string? unit,
            string? system,
            string? code)
        {
            if (value is null &&
                unit is null &&
                system is null &&
                code is null)
            {
                return null;
            }

            return new ObservationQuantityDto
            {
                Value = value,
                Unit = unit,
                System = system,
                Code = code
            };
        }

        private static ObservationDto ToDto(Observation o)
        {
            var result = new ObservationDto
            {
                Id = o.Id.ToString(),
                ResourceType = "Observation",
                Status = o.Status,

                Subject = new ObservationReferenceDto
                {
                    Reference = $"Patient/{o.PatientId}"
                },

                Encounter = o.EncounterId is Guid encounterId
                    ? new ObservationReferenceDto
                    {
                        Reference = $"Encounter/{encounterId}"
                    }
                    : null,

                Code = ToConcept(
                    o.CodeSystem,
                    o.CodeValue,
                    o.CodeDisplay,
                    o.CodeText),

                ValueQuantity = ToQuantity(
                    o.QuantityValue,
                    o.QuantityUnit,
                    o.QuantitySystem,
                    o.QuantityCode),

                ValueString = o.ValueString,

                EffectiveDateTime = o.EffectiveDateTime,
                Issued = o.Issued,

                Component = o.Components.Select(c =>
                    new ObservationComponentDto
                    {
                        Code = ToConcept(
                            c.CodeSystem,
                            c.CodeValue,
                            c.CodeDisplay,
                            c.CodeText),

                        ValueQuantity = ToQuantity(
                            c.QuantityValue,
                            c.QuantityUnit,
                            c.QuantitySystem,
                            c.QuantityCode)
                    }).ToList()
            };

            if (o.CategorySystem is not null ||
                o.CategoryCode is not null ||
                o.CategoryDisplay is not null)
            {
                result.Category.Add(ToConcept(
                    o.CategorySystem,
                    o.CategoryCode,
                    o.CategoryDisplay,
                    null));
            }

            if (o.ValueConceptSystem is not null ||
                o.ValueConceptCode is not null ||
                o.ValueConceptDisplay is not null ||
                o.ValueConceptText is not null)
            {
                result.ValueCodeableConcept = ToConcept(
                    o.ValueConceptSystem,
                    o.ValueConceptCode,
                    o.ValueConceptDisplay,
                    o.ValueConceptText);
            }

            return result;
        }
    }
}
