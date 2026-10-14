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

        public async Task<PatientConsent?> GetLatestByPatientAndInstitutionAsync(
            Guid patientId,
            Guid institutionId)
        {
            return await _dbSet
                .Where(c =>
                    c.PatientId == patientId &&
                    c.InstitutionId == institutionId)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefaultAsync();
        }
    }
}
