using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class ConditionRepository : GenericRepository<Condition>, IConditionRepository
    {
        public ConditionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Condition>> GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .Where(c => c.PatientId == patientId)
                .ToListAsync();
        }
    }
}
