
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class OrganizationRepository: GenericRepository<Organization>, IOrganizationRepository
    {
        public OrganizationRepository(AppDbContext context)
            : base(context)
        {
        }

        private IQueryable<Organization> WithDetails()
        {
            return _dbSet
                .Include(o => o.Identifier)
                .Include(o => o.Address)
                .Include(o => o.Telecom)
                .Include(o => o.Type)
                .AsSplitQuery();
        }

        public async Task<List<Organization>> GetAllWithDetailsAsync()
        {
            return await WithDetails()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Organization?> GetByIdWithDetailsAsync(Guid id)
        {
            return await WithDetails()
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Organization?> GetByIdentifierAsync(
            string system, string value)
        {
            return await WithDetails()
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.Identifier.Any(i =>
                        i.System == system &&
                        i.Value == value));
        }

        public void ReplaceDetails(
            Organization organization,
            List<OrganizationIdentifier> identifiers,
            List<OrganizationAddress> addresses,
            List<OrganizationTelecom> telecom,
            List<OrganizationType> types)
        {
            // Mantém identificadores que continuam iguais.
            var requestedKeys = identifiers
                .Select(i => (i.System, i.Value))
                .ToHashSet();

            foreach (var existing in organization.Identifier.ToList())
            {
                if (!requestedKeys.Contains(
                    (existing.System, existing.Value)))
                {
                    _context.Set<OrganizationIdentifier>()
                        .Remove(existing);

                    organization.Identifier.Remove(existing);
                }
            }

            var currentKeys = organization.Identifier
                .Select(i => (i.System, i.Value))
                .ToHashSet();

            foreach (var identifier in identifiers)
            {
                if (currentKeys.Add(
                    (identifier.System, identifier.Value)))
                {
                    organization.Identifier.Add(identifier);
                }
            }

            ReplaceChildren(organization.Address, addresses);
            ReplaceChildren(organization.Telecom, telecom);
            ReplaceChildren(organization.Type, types);
        }

        private void ReplaceChildren<T>(
            ICollection<T> current,
            IEnumerable<T> replacement) where T : class
        {
            _context.Set<T>().RemoveRange(current.ToList());

            current.Clear();

            foreach (var item in replacement)
                current.Add(item);
        }
    }
}
