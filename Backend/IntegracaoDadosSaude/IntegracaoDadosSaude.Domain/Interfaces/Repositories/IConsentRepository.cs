
using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IConsentRepository : IGenericRepository<Consent>
    {
        Task<IEnumerable<Consent>> GetByPatientIdAsync(Guid patientId);

        Task<Consent?> GetLatestByPatientAndOrganizationAsync(
            Guid patientId,
            Guid organizationId);
    }
}
