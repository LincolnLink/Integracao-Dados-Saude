using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {

        private readonly AppDbContext _context;

        public PatientRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        
        public async Task<Patient?> GetByIdentifierAsync(string system, string value)
        {
            return await _context.Set<Patient>()
                .Include(p => p.Identifier)
                .FirstOrDefaultAsync(p =>
                    p.Identifier.Any(i =>
                        i.System == system &&
                        i.Value == value));
        }
    }
}
