using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;

public interface IObservationRepository : IGenericRepository<Observation>
{
    Task<List<Observation>> GetAllWithDetailsAsync();
    Task<Observation?> GetByIdWithDetailsAsync(Guid id);
    Task<Observation?> GetByIdForUpdateAsync(Guid id);
    Task<List<Observation>> GetByPatientIdAsync(Guid patientId);
    Task<List<Observation>> GetByEncounterIdAsync(Guid encounterId);
    void ReplaceComponents(Observation observation, List<ObservationComponent> components);
}
