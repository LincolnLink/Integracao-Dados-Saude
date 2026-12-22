using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class ImmunizationMap : IEntityTypeConfiguration<Immunization>
    {
        public void Configure(EntityTypeBuilder<Immunization> builder)
        {
            builder.ToTable("Immunizations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Encounter)
                .WithMany()
                .HasForeignKey(x => x.EncounterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.VaccineCodeSystem)
                .HasMaxLength(300);

            builder.Property(x => x.VaccineCodeValue)
                .HasMaxLength(150);

            builder.Property(x => x.VaccineCodeDisplay)
                .HasMaxLength(200);

            builder.Property(x => x.VaccineCodeText)
                .HasMaxLength(500);

            builder.Property(x => x.OccurrenceDateTime)
                .HasColumnType("datetimeoffset(3)")
                .IsRequired();

            builder.Property(x => x.PrimarySource)
                .IsRequired();

            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.EncounterId);
        }
    }
}
