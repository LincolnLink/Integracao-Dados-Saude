using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class ImmunizationRepository : GenericRepository<Immunization>, IImmunizationRepository
    {
        public ImmunizationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Immunization>> GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .Where(i => i.PatientId == patientId)
                .ToListAsync();
        }
    }
}
