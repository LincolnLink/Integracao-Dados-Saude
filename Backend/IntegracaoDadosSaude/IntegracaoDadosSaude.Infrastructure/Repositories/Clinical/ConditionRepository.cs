
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using IntegracaoDadosSaude.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class ConditionRepository
        : GenericRepository<Condition>, IConditionRepository
    {
        public ConditionRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<List<Condition>> GetByPatientIdAsync(
            Guid patientId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => c.PatientId == patientId)
                .OrderByDescending(c => c.RecordedDate)
                .ToListAsync();
        }

        public async Task<List<Condition>> GetByEncounterIdAsync(
            Guid encounterId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => c.EncounterId == encounterId)
                .OrderByDescending(c => c.RecordedDate)
                .ToListAsync();
        }
    }
}
