using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IInstitutionRepository : IGenericRepository<Institution>
    {
        Task<Institution?> GetByCnpjAsync(string cnpj);
    }
}
