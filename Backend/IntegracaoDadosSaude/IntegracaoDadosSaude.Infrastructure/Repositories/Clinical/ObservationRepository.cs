
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using IntegracaoDadosSaude.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class ObservationRepository
        : GenericRepository<Observation>, IObservationRepository
    {
        public ObservationRepository(AppDbContext context)
            : base(context)
        {
        }

        private IQueryable<Observation> WithDetails()
        {
            return _dbSet
                .Include(o => o.Patient)
                .Include(o => o.Encounter)
                .Include(o => o.Components)
                .AsSplitQuery();
        }

        public async Task<List<Observation>> GetAllWithDetailsAsync()
        {
            return await WithDetails()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Observation?> GetByIdWithDetailsAsync(Guid id)
        {
            return await WithDetails()
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Observation>> GetByPatientIdAsync(
            Guid patientId)
        {
            return await WithDetails()
                .AsNoTracking()
                .Where(o => o.PatientId == patientId)
                .OrderByDescending(o => o.EffectiveDateTime)
                .ToListAsync();
        }

        public async Task<List<Observation>> GetByEncounterIdAsync(
            Guid encounterId)
        {
            return await WithDetails()
                .AsNoTracking()
                .Where(o => o.EncounterId == encounterId)
                .ToListAsync();
        }

        public void ReplaceComponents(
            Observation observation,
            List<ObservationComponent> components)
        {
            _context.Set<ObservationComponent>()
                .RemoveRange(observation.Components.ToList());

            observation.Components.Clear();

            foreach (var component in components)
            {
                component.ObservationId = observation.Id;
                observation.Components.Add(component);
            }
        }
    }
}
