using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories;
using IntegracaoDadosSaude.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        public PatientRepository(AppDbContext context) : base(context)
        {
            
        }

        public async Task<List<Patient>> GetAllWithDetailsAsync()
        {
            return await _context.Set<Patient>()
                .Include(p => p.Name)
                .Include(p => p.Identifier)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Patient?> GetByIdentifierAsync(string system, string value)
        {
            return await _context.Set<Patient>()
                .Include(p => p.Identifier)
                .FirstOrDefaultAsync(p =>
                    p.Identifier.Any(i =>
                        i.System == system &&
                        i.Value == value));
        }

        public async Task<Patient?> GetByIdWithDetailsAsync(Guid id)
        {
            return await _context.Set<Patient>()
                .Include(p => p.Name)
                .Include(p => p.Identifier)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Patient>> FindByIdentifierCandidatesAsync( string system, string value)
        {
            return await _context.Set<Patient>()
                .Include(p => p.Name)
                .Include(p => p.Identifier)
                .AsSplitQuery()
                .Where(p => p.Identifier.Any(i =>
                    i.System == system && i.Value == value))
                .ToListAsync();
        }

        public void ReplaceDetails(Patient patient, List<PatientName> names, List<PatientIdentifier> identifiers)
        {
            _context.Set<PatientName>().RemoveRange(patient.Name.ToList());

            _context.Set<PatientIdentifier>().RemoveRange(patient.Identifier.ToList());

            patient.Name.Clear();
            patient.Identifier.Clear();

            foreach (var name in names)
            {
                name.PatientId = patient.Id;
                patient.Name.Add(name);
            }

            foreach (var identifier in identifiers)
            {
                identifier.PatientId = patient.Id;
                patient.Identifier.Add(identifier);
            }
        }
    }
}
