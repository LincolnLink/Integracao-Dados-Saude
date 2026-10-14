using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class ProfessionalRepository : GenericRepository<Professional>, IProfessionalRepository
    {
        public ProfessionalRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Professional?> GetByRegistrationAsync(
            string councilType,
            string registrationNumber,
            string registrationState)
        {
            return await _dbSet.FirstOrDefaultAsync(p =>
                p.CouncilType == councilType &&
                p.RegistrationNumber == registrationNumber &&
                p.RegistrationState == registrationState);
        }
    }
}
