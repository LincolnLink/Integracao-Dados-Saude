using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Infrastructure.Context;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class ConsentRepository : GenericRepository<Consent>, IConsentRepository
    {
        public ConsentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Consent>> GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .Where(c => c.PatientId == patientId)
                .ToListAsync();
        }

        public async Task<Consent?> GetLatestByPatientAndOrganizationAsync(
            Guid patientId,
            Guid organizationId)
        {
            return await _dbSet
                .Where(c =>
                    c.PatientId == patientId &&
                    c.OrganizationId == organizationId)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefaultAsync();
        }
    }
}
