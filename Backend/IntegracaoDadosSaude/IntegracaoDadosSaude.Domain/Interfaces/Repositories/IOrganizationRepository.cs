using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IOrganizationRepository : IGenericRepository<Organization>
    {
        Task<Organization?> GetByIdentifierAsync(string system,string value);

        Task<List<Organization>> GetAllWithIdentifiersAsync();

        Task<Organization?> GetByIdWithIdentifiersAsync(Guid id);
    }
}
