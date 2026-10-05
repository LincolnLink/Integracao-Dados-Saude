using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces
{
    public interface IProfessionalRepository
    {
        Task<IEnumerable<Professional>> GetAllAsync();

        Task<Professional?> GetByIdAsync(Guid id);

        Task<Professional?> GetByRegistrationAsync(
            string councilType,
            string registrationNumber,
            string registrationState);

        Task AddAsync(Professional professional);

        Task UpdateAsync(Professional professional);
    }
}
