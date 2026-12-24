using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class ProcedureRepository : GenericRepository<Procedure>,
        IProcedureRepository
    {
        private readonly AppDbContext _context;

        public ProcedureRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Procedure>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Include(p => p.ReasonConditions)
                .OrderByDescending(p => p.PerformedStart)
                .ToListAsync();
        }

        public async Task<Procedure?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(p => p.ReasonConditions)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Procedure>> GetByPatientIdAsync(
            Guid patientId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(p => p.ReasonConditions)
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.PerformedStart)
                .ToListAsync();
        }

        public async Task<IEnumerable<Procedure>> GetByEncounterIdAsync(
            Guid encounterId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(p => p.ReasonConditions)
                .Where(p => p.EncounterId == encounterId)
                .OrderByDescending(p => p.PerformedStart)
                .ToListAsync();
        }

        public async Task<Procedure?> GetByIdForUpdateAsync(Guid id)
        {
            return await _dbSet
                .AsTracking()
                .Include(p => p.ReasonConditions)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Condition>> GetReasonConditionsAsync(
            Guid patientId,
            IEnumerable<Guid> conditionIds)
        {
            var ids = conditionIds.Distinct().ToList();

            if (ids.Count == 0)
                return new List<Condition>();

            return await _context.Set<Condition>()
                .AsTracking()
                .Where(c => c.PatientId == patientId &&
                            ids.Contains(c.Id))
                .ToListAsync();
        }
    }
}