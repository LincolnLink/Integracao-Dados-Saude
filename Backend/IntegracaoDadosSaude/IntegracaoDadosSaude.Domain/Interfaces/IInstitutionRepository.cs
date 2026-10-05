using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces
{
    public interface IInstitutionRepository
    {
        Task<IEnumerable<Institution>> GetAllAsync();

        Task<Institution?> GetByIdAsync(Guid id);

        Task<Institution?> GetByCnpjAsync(string cnpj);

        Task AddAsync(Institution institution);

        Task UpdateAsync(Institution institution);
    }
}
