using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class ObservationRepository : GenericRepository<Observation>, IObservationRepository
    {
        public ObservationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Observation>> GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .Where(o => o.PatientId == patientId)
                .ToListAsync();
        }
    }
}
