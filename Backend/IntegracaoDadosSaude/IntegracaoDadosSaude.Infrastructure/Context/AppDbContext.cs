using IntegracaoDadosSaude.Domain.Entities;
using IntegracaoDadosSaude.Domain.Entities.Auditing;
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;

namespace IntegracaoDadosSaude.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Organization> Organizations { get; set; }

        public DbSet<OrganizationIdentifier> OrganizationIdentifiers { get; set; }

        public DbSet<Practitioner> Practitioners { get; set; }

        public DbSet<Patient> Patients { get; set; }

        public DbSet<AccessLog> AccessLogs { get; set; }

        public DbSet<AllergyIntolerance> AllergyIntolerances { get; set; }

        public DbSet<Condition> Conditions { get; set; }

        public DbSet<Immunization> Immunizations { get; set; }               

        public DbSet<Observation> Observations { get; set; }

        public DbSet<Procedure> Procedures { get; set; }

        public DbSet<ImportHistory> ImportHistories { get; set; }

        public DbSet<PractitionerRole> PractitionerRoles { get; set; }

        public DbSet<MedicationRequest> MedicationRequests { get; set; }

        public DbSet<MedicationAdministration> MedicationAdministrations { get; set; }

        public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

        public DbSet<Encounter> Encounters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);
        }
    }
}
