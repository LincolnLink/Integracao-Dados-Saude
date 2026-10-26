using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class AccessLogRepository : GenericRepository<AccessLog>, IAccessLogRepository
    {
        public AccessLogRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AccessLog>> GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.OccurredAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AccessLog>> GetByPractitionerIdAsync(Guid practitionerId)
        {
            return await _dbSet
                .Where(a => a.PractitionerId == practitionerId)
                .OrderByDescending(a => a.OccurredAt)
                .ToListAsync();
        }
    }
}
