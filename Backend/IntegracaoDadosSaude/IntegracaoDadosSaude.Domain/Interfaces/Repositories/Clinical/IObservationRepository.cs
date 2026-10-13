
using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IObservationRepository : IGenericRepository<Observation>
    {
        Task<IEnumerable<Observation>> GetByPatientIdAsync(Guid patientId);
    }
}
