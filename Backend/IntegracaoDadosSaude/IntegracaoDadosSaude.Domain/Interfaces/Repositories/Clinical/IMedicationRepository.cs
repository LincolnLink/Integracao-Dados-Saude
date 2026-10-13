
using IntegracaoDadosSaude.Domain.Entities.Clinical;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical
{
    public interface IMedicationRepository : IGenericRepository<Medication>
    {
        Task<IEnumerable<Medication>> GetByPatientIdAsync(Guid patientId);
    }
}
