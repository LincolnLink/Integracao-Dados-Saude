using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class ProcedureRepository : GenericRepository<Procedure>, IProcedureRepository
    {
        public ProcedureRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Procedure>> GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .Where(p => p.PatientId == patientId)
                .ToListAsync();
        }
    }
}
