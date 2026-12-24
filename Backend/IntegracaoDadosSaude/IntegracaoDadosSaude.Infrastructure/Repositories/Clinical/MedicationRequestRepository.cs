using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class MedicationRequestRepository: GenericRepository<MedicationRequest>, IMedicationRequestRepository
    {
        public MedicationRequestRepository(AppDbContext context): base(context)
        {
        }

        public async Task<List<MedicationRequest>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Include(m => m.ReasonConditions)
                .OrderByDescending(m => m.AuthoredOn)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<MedicationRequest?> GetByIdWithDetailsAsync(
            Guid id)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(m => m.ReasonConditions)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<MedicationRequest>> GetByPatientIdAsync(
            Guid patientId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(m => m.ReasonConditions)
                .Where(m => m.PatientId == patientId)
                .OrderByDescending(m => m.AuthoredOn)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<List<MedicationRequest>> GetByEncounterIdAsync(
            Guid encounterId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(m => m.ReasonConditions)
                .Where(m => m.EncounterId == encounterId)
                .OrderByDescending(m => m.AuthoredOn)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<MedicationRequest?> GetByIdForUpdateAsync(
            Guid id)
        {
            return await _dbSet
                .AsTracking()
                .Include(m => m.ReasonConditions)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbSet
                .AnyAsync(m => m.Id == id);
        }

        public async Task<List<Condition>> GetReasonsAsync(
            Guid patientId,
            Guid[] ids)
        {
            if (ids.Length == 0)
                return new List<Condition>();

            return await _context.Set<Condition>()
                .AsTracking()
                .Where(c => c.PatientId == patientId &&
                            ids.Contains(c.Id))
                .ToListAsync();
        }
    }
}