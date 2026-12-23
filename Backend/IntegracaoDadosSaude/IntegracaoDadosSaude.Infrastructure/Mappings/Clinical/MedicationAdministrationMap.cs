
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class MedicationAdministrationMap
        : IEntityTypeConfiguration<MedicationAdministration>
    {
        public void Configure(
            EntityTypeBuilder<MedicationAdministration> builder)
        {
            builder.ToTable("MedicationAdministrations");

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

            builder.HasOne(x => x.ReasonCondition)
                .WithMany()
                .HasForeignKey(x => x.ReasonConditionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.MedicationCodeSystem)
                .HasMaxLength(300);

            builder.Property(x => x.MedicationCode)
                .HasMaxLength(150);

            builder.Property(x => x.MedicationDisplay)
                .HasMaxLength(500);

            builder.Property(x => x.MedicationText)
                .HasMaxLength(500);

            builder.Property(x => x.EffectiveDateTime)
                .HasColumnType("datetimeoffset(3)")
                .IsRequired();

            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.EncounterId);
            builder.HasIndex(x => x.ReasonConditionId);
        }
    }
}
