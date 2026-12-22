using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class EncounterHospitalizationMap
        : IEntityTypeConfiguration<EncounterHospitalization>
    {
        public void Configure(
            EntityTypeBuilder<EncounterHospitalization> builder)
        {
            builder.ToTable("EncounterHospitalization");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Encounter)
                .WithOne(x => x.Hospitalization)
                .HasForeignKey<EncounterHospitalization>(
                    x => x.EncounterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.DischargeDispositionSystem)
                .HasMaxLength(300);

            builder.Property(x => x.DischargeDispositionCode)
                .HasMaxLength(150);

            builder.Property(x => x.DischargeDispositionDisplay)
                .HasMaxLength(200);

            builder.Property(x => x.DischargeDispositionText)
                .HasMaxLength(500);

            builder.HasIndex(x => x.EncounterId)
                .IsUnique();
        }
    }
}
