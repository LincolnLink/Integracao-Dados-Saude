using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical;

public class ObservationRepository : GenericRepository<Observation>, IObservationRepository
{
    public ObservationRepository(AppDbContext context) : base(context) { }

    private IQueryable<Observation> WithDetails() => _dbSet
        .Include(o => o.Patient)
        .Include(o => o.Encounter)
        .Include(o => o.Components)
        .AsSplitQuery();

    private static IOrderedQueryable<Observation> Ordered(IQueryable<Observation> query) =>
        query.OrderByDescending(o => o.EffectiveDateTime).ThenBy(o => o.Id);

    public Task<List<Observation>> GetAllWithDetailsAsync() =>
        Ordered(WithDetails().AsNoTracking()).ToListAsync();

    public Task<Observation?> GetByIdWithDetailsAsync(Guid id) =>
        WithDetails().AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);

    // O PUT altera a entidade e substitui a coleção no mesmo contexto.
    public Task<Observation?> GetByIdForUpdateAsync(Guid id) =>
        WithDetails().AsTracking().FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Observation>> GetByPatientIdAsync(Guid patientId) =>
        Ordered(WithDetails().AsNoTracking().Where(o => o.PatientId == patientId))
            .ToListAsync();

    public Task<List<Observation>> GetByEncounterIdAsync(Guid encounterId) =>
        Ordered(WithDetails().AsNoTracking().Where(o => o.EncounterId == encounterId))
            .ToListAsync();

    public void ReplaceComponents(Observation observation, List<ObservationComponent> components)
    {
        _context.Set<ObservationComponent>().RemoveRange(observation.Components.ToList());
        observation.Components.Clear();
        foreach (var component in components)
        {
            component.ObservationId = observation.Id;
            observation.Components.Add(component);
        }
    }
}
