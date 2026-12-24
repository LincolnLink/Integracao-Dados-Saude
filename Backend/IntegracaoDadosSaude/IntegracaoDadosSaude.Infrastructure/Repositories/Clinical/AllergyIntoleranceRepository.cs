
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using IntegracaoDadosSaude.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class AllergyIntoleranceRepository
        : GenericRepository<AllergyIntolerance>,
          IAllergyIntoleranceRepository
    {
        public AllergyIntoleranceRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<List<AllergyIntolerance>> GetByPatientIdAsync(
            Guid patientId)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.RecordedDate)
                .ToListAsync();
        }
    }
}
