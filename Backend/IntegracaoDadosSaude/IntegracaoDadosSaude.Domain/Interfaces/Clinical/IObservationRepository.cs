using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Clinical
{
    public interface IObservationRepository
    {
        Task<IEnumerable<Observation>> GetByPatientIdAsync(Guid patientId);

        Task<Observation?> GetByIdAsync(Guid id);

        Task AddAsync(Observation observation);

        Task UpdateAsync(Observation observation);
    }
}
