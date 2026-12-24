
using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class PractitionerRepository
        : GenericRepository<Practitioner>, IPractitionerRepository
    {
        public PractitionerRepository(AppDbContext context)
            : base(context)
        {
        }

        private IQueryable<Practitioner> WithDetails()
        {
            return _context.Set<Practitioner>()
                .Include(p => p.Name)
                .Include(p => p.Identifier)
                .Include(p => p.Telecom)
                .Include(p => p.Address)
                .AsSplitQuery();
        }

        public async Task<List<Practitioner>> GetAllWithDetailsAsync()
        {
            return await WithDetails()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Practitioner?> GetByIdWithDetailsAsync(Guid id)
        {
            return await WithDetails()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Practitioner?> GetByIdentifierAsync(
            string system, string value)
        {
            return await WithDetails()
                .FirstOrDefaultAsync(p =>
                    p.Identifier.Any(i =>
                        i.System == system &&
                        i.Value == value));
        }

        public void ReplaceDetails(
            Practitioner practitioner,
            List<PractitionerName> names,
            List<PractitionerIdentifier> identifiers,
            List<PractitionerTelecom> telecom,
            List<PractitionerAddress> addresses)
        {
            ReplaceChildren(practitioner.Name, names);
            ReplaceChildren(practitioner.Telecom, telecom);
            ReplaceChildren(practitioner.Address, addresses);

            // Preserva identificadores que não mudaram.
            var requestedKeys = identifiers
                .Select(i => (i.System, i.Value))
                .ToHashSet();

            foreach (var existing in practitioner.Identifier.ToList())
            {
                if (!requestedKeys.Contains(
                    (existing.System, existing.Value)))
                {
                    _context.Set<PractitionerIdentifier>()
                        .Remove(existing);

                    practitioner.Identifier.Remove(existing);
                }
            }

            var currentKeys = practitioner.Identifier
                .Select(i => (i.System, i.Value))
                .ToHashSet();

            foreach (var identifier in identifiers)
            {
                if (currentKeys.Add(
                    (identifier.System, identifier.Value)))
                {
                    practitioner.Identifier.Add(identifier);
                }
            }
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
