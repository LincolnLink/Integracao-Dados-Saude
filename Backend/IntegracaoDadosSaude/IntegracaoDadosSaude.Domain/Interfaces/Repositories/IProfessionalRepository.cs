using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Domain.Interfaces.Repositories
{
    public interface IProfessionalRepository : IGenericRepository<Professional>
    {
        Task<Professional?> GetByRegistrationAsync(
            string councilType,
            string registrationNumber,
            string registrationState);
    }
}
