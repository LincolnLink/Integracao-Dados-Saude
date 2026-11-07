using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class AllergyIntoleranceRepository : GenericRepository<AllergyIntolerance>, IAllergyIntoleranceRepository
    {
        public AllergyIntoleranceRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AllergyIntolerance>> GetByPatientIdAsync(Guid patientId)
        {
            return await _dbSet
                .Where(a => a.PatientId == patientId)
                .ToListAsync();
        }
    }
}
