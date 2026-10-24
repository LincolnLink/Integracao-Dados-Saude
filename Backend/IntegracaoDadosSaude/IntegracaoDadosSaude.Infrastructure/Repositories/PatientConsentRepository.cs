using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Infrastructure.Context;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class PatientConsentRepository : GenericRepository<PatientConsent>, IPatientConsentRepository
    {
        public PatientConsentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PatientConsent>> GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .Where(c => c.PatientId == patientId)
                .ToListAsync();
        }

        public async Task<PatientConsent?> GetLatestByPatientAndOrganizationAsync(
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
