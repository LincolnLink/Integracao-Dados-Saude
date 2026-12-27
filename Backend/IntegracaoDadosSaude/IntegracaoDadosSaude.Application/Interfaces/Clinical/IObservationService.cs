using IntegracaoDadosSaude.Application.DTOs.Clinical.Observation;

namespace IntegracaoDadosSaude.Application.Interfaces.Clinical;

public interface IObservationService
{
    Task<IEnumerable<ObservationDto>> GetAllAsync();
    Task<ObservationDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<ObservationDto>> GetByPatientIdAsync(Guid patientId);
    Task<IEnumerable<ObservationDto>> GetByEncounterIdAsync(Guid encounterId);
    Task<ObservationDto> CreateAsync(CreateObservationDto dto);
    Task<bool> UpdateAsync(Guid id, UpdateObservationDto dto);

    // Uso pelo importador de Bundles já validados. Não exposto pelo controller.
    Task<bool> ImportAsync(ObservationDto dto, IReadOnlyDictionary<string, Guid> references);
}
