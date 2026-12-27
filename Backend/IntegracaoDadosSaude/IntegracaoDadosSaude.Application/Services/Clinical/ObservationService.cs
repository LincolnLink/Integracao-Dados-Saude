using System.Text.Json;
using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;
using IntegracaoDadosSaude.Application.Interfaces.Clinical;
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;

namespace IntegracaoDadosSaude.Application.Services.Clinical;

public class ObservationService : IObservationService
{
    private readonly IObservationRepository _repository;
    private readonly IGenericRepository<Patient> _patients;
    private readonly IGenericRepository<Encounter> _encounters;
    private readonly IUnitOfWork _unitOfWork;

    public ObservationService(IObservationRepository repository,
        IGenericRepository<Patient> patients, IGenericRepository<Encounter> encounters,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _patients = patients;
        _encounters = encounters;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ObservationDto>> GetAllAsync() =>
        (await _repository.GetAllWithDetailsAsync()).Select(ToDto).ToList();

    public async Task<ObservationDto?> GetByIdAsync(Guid id) =>
        await _repository.GetByIdWithDetailsAsync(id) is { } item ? ToDto(item) : null;

    public async Task<IEnumerable<ObservationDto>> GetByPatientIdAsync(Guid patientId) =>
        (await _repository.GetByPatientIdAsync(patientId)).Select(ToDto).ToList();

    public async Task<IEnumerable<ObservationDto>> GetByEncounterIdAsync(Guid encounterId) =>
        (await _repository.GetByEncounterIdAsync(encounterId)).Select(ToDto).ToList();

    public async Task<ObservationDto> CreateAsync(CreateObservationDto dto)
    {
        var item = MapObservation(dto, Guid.NewGuid(), null);
        await InsertAsync(item);
        return ToDto(item);
    }

    // O importador deve verificar previamente o relatório FHIR do lote e resolver o índice.
    public async Task<bool> ImportAsync(ObservationDto dto, IReadOnlyDictionary<string, Guid> references)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(references);
        if (!Guid.TryParse(dto.Id, out var id) || id == Guid.Empty)
            throw new ArgumentException("O ID de origem da observação deve ser um GUID válido.");

        var item = MapObservation(dto, id, references);
        var existing = await _repository.GetByIdWithDetailsAsync(id);
        if (existing != null)
        {
            if (!JsonElement.DeepEquals(ObservationJson.Resource(ToDto(existing)),
                                        ObservationJson.Resource(ToDto(item))))
                throw new ArgumentException("Já existe uma observação diferente com o mesmo ID.");
            return false;
        }
        await InsertAsync(item);
        return true;
    }

    private async Task InsertAsync(Observation item)
    {
        await ValidateReferencesAsync(item);
        await _repository.AddAsync(item);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateObservationDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.Id != null && (!Guid.TryParse(dto.Id, out var bodyId) || id != bodyId))
            throw new ArgumentException("O ID do JSON deve corresponder ao ID da URL.");

        var updated = MapObservation(dto, id, null);
        var existing = await _repository.GetByIdForUpdateAsync(id);
        if (existing == null) return false;
        if (existing.PatientId != updated.PatientId)
            throw new ArgumentException("Não é permitido transferir uma observação para outro paciente.");

        await ValidateReferencesAsync(updated);
        CopyFields(existing, updated);
        _repository.ReplaceComponents(existing, updated.Components.ToList());
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private async Task ValidateReferencesAsync(Observation item)
    {
        if (await _patients.GetByIdAsync(item.PatientId) == null)
            throw new ArgumentException("O paciente informado não existe.");
        if (item.EncounterId is not Guid id) return;
        var encounter = await _encounters.GetByIdAsync(id);
        if (encounter == null) throw new ArgumentException("O atendimento informado não existe.");
        if (encounter.PatientId != item.PatientId)
            throw new ArgumentException("O atendimento pertence a outro paciente.");
    }

    private static Guid ReadReference(string? reference, string type,
        IReadOnlyDictionary<string, Guid>? references)
    {
        if (string.IsNullOrWhiteSpace(reference))
            throw new ArgumentException($"Referência de {type} ausente.");

        if (references != null)
        {
            if (references.TryGetValue($"{type}|{reference}", out var mapped) && mapped != Guid.Empty)
                return mapped;
            throw new ArgumentException($"Referência de {type} não resolvida no índice do Bundle.");
        }

        var parts = reference.Split('/');
        if (parts.Length != 2 || parts[0] != type ||
            !Guid.TryParse(parts[1], out var id) || id == Guid.Empty)
            throw new ArgumentException($"Use {type}/GUID.");
        return id;
    }

    private static void CheckQuantity(ObservationQuantityDto? q, string field)
    {
        if (q == null) return;
        if (q.Value == null && string.IsNullOrWhiteSpace(q.Unit) &&
            string.IsNullOrWhiteSpace(q.System) && string.IsNullOrWhiteSpace(q.Code))
            throw new ArgumentException($"{field} está vazio.");
        if (q.Value is decimal n && (n <= -100000000000000000000m ||
            n >= 100000000000000000000m || decimal.Round(n, 18) != n))
            throw new ArgumentException($"{field}.value excede a precisão decimal(38,18).");
    }

    private static Observation MapObservation(CreateObservationDto dto, Guid id,
        IReadOnlyDictionary<string, Guid>? references)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.ResourceType != "Observation")
            throw new ArgumentException("O resourceType deve ser Observation.");
        if (string.IsNullOrWhiteSpace(dto.Status))
            throw new ArgumentException("O status é obrigatório.");
        if (dto.Category is { Count: > 1 } || dto.Category is { Count: 1 } && dto.Category[0] == null)
            throw new ArgumentException("Informe no máximo uma categoria válida.");
        var category = dto.Category?.FirstOrDefault();
        if (category?.Text != null)
            throw new ArgumentException("O modelo atual não armazena category.text.");
        var cat = ObservationCodingRules.Single(category, "category");
        var val = ObservationCodingRules.Single(dto.ValueCodeableConcept, "valueCodeableConcept");
        int count = (dto.ValueQuantity != null ? 1 : 0) +
                    (dto.ValueCodeableConcept != null ? 1 : 0) +
                    (dto.ValueString != null ? 1 : 0);
        if (count > 1) throw new ArgumentException("Informe somente um tipo de value[x].");
        if (dto.ValueString != null && string.IsNullOrWhiteSpace(dto.ValueString))
            throw new ArgumentException("valueString não pode estar vazio.");
        CheckQuantity(dto.ValueQuantity, "valueQuantity");

        var item = new Observation
        {
            Id = id,
            PatientId = ReadReference(dto.Subject?.Reference, "Patient", references),
            EncounterId = dto.Encounter == null ? null :
                ReadReference(dto.Encounter.Reference, "Encounter", references),
            Status = dto.Status,
            CategorySystem = cat?.System,
            CategoryCode = cat?.Code,
            CategoryDisplay = cat?.Display,
            QuantityValue = dto.ValueQuantity?.Value,
            QuantityUnit = dto.ValueQuantity?.Unit,
            QuantitySystem = dto.ValueQuantity?.System,
            QuantityCode = dto.ValueQuantity?.Code,
            ValueConceptSystem = val?.System,
            ValueConceptCode = val?.Code,
            ValueConceptDisplay = val?.Display,
            ValueConceptText = dto.ValueCodeableConcept?.Text,
            ValueString = dto.ValueString,
            EffectiveDateTime = dto.EffectiveDateTime,
            Issued = dto.Issued
        };

        foreach (var part in dto.Component ?? new List<ObservationComponentDto>())
        {
            if (part == null) throw new ArgumentException("Componente nulo.");
            var code = ObservationCodingRules.Single(part.Code, "component.code", true);
            CheckQuantity(part.ValueQuantity, "component.valueQuantity");
            item.Components.Add(new ObservationComponent
            {
                Id = Guid.NewGuid(),
                ObservationId = id,
                CodeSystem = code?.System,
                CodeValue = code?.Code,
                CodeDisplay = code?.Display,
                CodeText = part.Code.Text,
                QuantityValue = part.ValueQuantity?.Value,
                QuantityUnit = part.ValueQuantity?.Unit,
                QuantitySystem = part.ValueQuantity?.System,
                QuantityCode = part.ValueQuantity?.Code
            });
        }
        ObservationCodingRules.SetMainCode(item, dto.Code);
        return item;
    }

    private static void CopyFields(Observation target, Observation source)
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

    private static ObservationCodeableConceptDto ToConcept(string? system, string? code,
        string? display, string? text)
    {
        var result = new ObservationCodeableConceptDto { Text = text };
        if (system != null || code != null || display != null)
            result.Coding.Add(new ObservationCodingDto
            {
                System = system,
                Code = code,
                Display = display
            });
        return result;
    }

    private static ObservationQuantityDto? ToQuantity(decimal? value, string? unit,
        string? system, string? code) =>
        value == null && unit == null && system == null && code == null ? null :
        new ObservationQuantityDto { Value = value, Unit = unit, System = system, Code = code };

    private static ObservationDto ToDto(Observation o)
    {
        var result = new ObservationDto
        {
            Id = o.Id.ToString(),
            ResourceType = "Observation",
            Status = o.Status,
            Subject = new ObservationReferenceDto { Reference = $"Patient/{o.PatientId}" },
            Encounter = o.EncounterId is Guid id
                ? new ObservationReferenceDto { Reference = $"Encounter/{id}" } : null,
            Code = ToConcept(o.CodeSystem, o.CodeValue, o.CodeDisplay, o.CodeText),
            ValueQuantity = ToQuantity(o.QuantityValue, o.QuantityUnit, o.QuantitySystem, o.QuantityCode),
            ValueString = o.ValueString,
            EffectiveDateTime = o.EffectiveDateTime,
            Issued = o.Issued,
            Component = o.Components.OrderBy(c => c.CodeSystem, StringComparer.Ordinal)
                .ThenBy(c => c.CodeValue, StringComparer.Ordinal)
                .ThenBy(c => c.QuantityValue)
                .Select(c => new ObservationComponentDto
                {
                    Code = ToConcept(c.CodeSystem, c.CodeValue, c.CodeDisplay, c.CodeText),
                    ValueQuantity = ToQuantity(c.QuantityValue, c.QuantityUnit, c.QuantitySystem, c.QuantityCode)
                }).ToList()
        };
        if (o.CategorySystem != null || o.CategoryCode != null || o.CategoryDisplay != null)
            result.Category.Add(ToConcept(o.CategorySystem, o.CategoryCode, o.CategoryDisplay, null));
        if (o.ValueConceptSystem != null || o.ValueConceptCode != null ||
            o.ValueConceptDisplay != null || o.ValueConceptText != null)
            result.ValueCodeableConcept = ToConcept(o.ValueConceptSystem, o.ValueConceptCode,
                o.ValueConceptDisplay, o.ValueConceptText);
        ObservationCodingRules.AppendAdditional(o, result.Code);
        return result;
    }
}
