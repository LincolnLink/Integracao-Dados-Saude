
using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IOrganizationRepository: IGenericRepository<Organization>
    {
        Task<List<Organization>> GetAllWithDetailsAsync();

        Task<Organization?> GetByIdWithDetailsAsync(Guid id);

        Task<Organization?> GetByIdentifierAsync(
            string system, string value);

        void ReplaceDetails(
            Organization organization,
            List<OrganizationIdentifier> identifiers,
            List<OrganizationAddress> addresses,
            List<OrganizationTelecom> telecom,
            List<OrganizationType> types);
    }
}
