using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class PractitionerRepository : GenericRepository<Practitioner>, IPractitionerRepository
    {
        public PractitionerRepository(AppDbContext context) : base(context)
        {
        }

        //public async Task<Practitioner?> GetByRegistrationAsync(
        //    string councilType,
        //    string registrationNumber,
        //    string registrationState)
        //{
        //    return await _dbSet.FirstOrDefaultAsync(p =>
        //        p.CouncilType == councilType &&
        //        p.RegistrationNumber == registrationNumber &&
        //        p.RegistrationState == registrationState);
        //}
    }
}
