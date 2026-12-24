using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class MedicationAdministrationRepository: GenericRepository<MedicationAdministration>, IMedicationAdministrationRepository
    {
        public MedicationAdministrationRepository(AppDbContext context): base(context)
        {
        }

        public async Task<List<MedicationAdministration>>
            GetAllWithDetailsAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .OrderByDescending(m => m.EffectiveDateTime)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<MedicationAdministration?>
            GetByIdWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<MedicationAdministration>>
            GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(m => m.PatientId == patientId)
                .OrderByDescending(m => m.EffectiveDateTime)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<List<MedicationAdministration>>
            GetByEncounterIdAsync(Guid encounterId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(m => m.EncounterId == encounterId)
                .OrderByDescending(m => m.EffectiveDateTime)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<MedicationAdministration?>
            GetByIdForUpdateAsync(Guid id)
        {
            return await _dbSet
                .AsTracking()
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