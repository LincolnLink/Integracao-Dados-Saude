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

        public async Task<IEnumerable<AccessLog>> GetByProfessionalIdAsync(Guid professionalId)
        {
            return await _dbSet
                .Where(a => a.ProfessionalId == professionalId)
                .OrderByDescending(a => a.OccurredAt)
                .ToListAsync();
        }
    }
}
