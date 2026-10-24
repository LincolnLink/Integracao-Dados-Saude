using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class OrganizationRepository : GenericRepository<Organization>, IOrganizationRepository
    {
        public OrganizationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Organization?> GetByIdentifierAsync(
            string system,
            string value)
        {
            return await _dbSet
                .Include(o => o.Identifier)
                .FirstOrDefaultAsync(o =>
                    o.Identifier.Any(i =>
                        i.System == system &&
                        i.Value == value));
        }

        public async Task<List<Organization>> GetAllWithIdentifiersAsync()
        {
            return await _dbSet
                .Include(o => o.Identifier)
                .ToListAsync();
        }

        public async Task<Organization?> GetByIdWithIdentifiersAsync(Guid id)
        {
            return await _dbSet
                .Include(o => o.Identifier)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
