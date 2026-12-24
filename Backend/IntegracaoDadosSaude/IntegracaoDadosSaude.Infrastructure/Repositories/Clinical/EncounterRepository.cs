
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using IntegracaoDadosSaude.Domain.Interfaces.Repositories.Clinical;
using IntegracaoDadosSaude.Infrastructure.Context;
using IntegracaoDadosSaude.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Repositories.Clinical
{
    public class EncounterRepository: GenericRepository<Encounter>, IEncounterRepository
    {
        public EncounterRepository(AppDbContext context)
            : base(context)
        {
        }

        private IQueryable<Encounter> WithDetails()
        {
            return _dbSet
                .Include(e => e.Patient)
                .Include(e => e.Organization)
                .Include(e => e.Participants)
                    .ThenInclude(p => p.Practitioner)
                .Include(e => e.Participants)
                    .ThenInclude(p => p.PractitionerRole)
                .Include(e => e.Type)
                .Include(e => e.ReasonCode)
                .Include(e => e.Hospitalization)
                .AsSplitQuery();
        }

        public async Task<List<Encounter>> GetAllWithDetailsAsync()
        {
            return await WithDetails()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Encounter?> GetByIdWithDetailsAsync(Guid id)
        {
            return await WithDetails()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<Encounter>> GetByPatientIdAsync(
            Guid patientId)
        {
            return await WithDetails()
                .AsNoTracking()
                .Where(e => e.PatientId == patientId)
                .ToListAsync();
        }


        public void ReplaceDetails(
            Encounter encounter,
            List<EncounterParticipant> participants,
            List<EncounterType> types,
            List<EncounterReasonCode> reasons,
            EncounterHospitalization? hospitalization)
        {
            ReplaceChildren(encounter.Participants, participants);
            ReplaceChildren(encounter.Type, types);
            ReplaceChildren(encounter.ReasonCode, reasons);

            if (hospitalization is null)
            {
                if (encounter.Hospitalization is not null)
                {
                    _context.Set<EncounterHospitalization>()
                        .Remove(encounter.Hospitalization);

                    encounter.Hospitalization = null;
                }
            }
            else if (encounter.Hospitalization is null)
            {
                encounter.Hospitalization = hospitalization;
            }
            else
            {
                var existing = encounter.Hospitalization;

                existing.DischargeDispositionSystem =
                    hospitalization.DischargeDispositionSystem;

                existing.DischargeDispositionCode =
                    hospitalization.DischargeDispositionCode;

                existing.DischargeDispositionDisplay =
                    hospitalization.DischargeDispositionDisplay;

                existing.DischargeDispositionText =
                    hospitalization.DischargeDispositionText;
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
