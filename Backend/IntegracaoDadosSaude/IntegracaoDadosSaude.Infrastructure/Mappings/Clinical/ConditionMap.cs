using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class ConditionMap : IEntityTypeConfiguration<Condition>
    {
        public void Configure(EntityTypeBuilder<Condition> builder)
        {
            builder.ToTable("Conditions");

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

            builder.Property(x => x.ClinicalStatusSystem)
                .HasMaxLength(300);

            builder.Property(x => x.ClinicalStatusCode)
                .HasMaxLength(50);

            builder.Property(x => x.VerificationStatusSystem)
                .HasMaxLength(300);

            builder.Property(x => x.VerificationStatusCode)
                .HasMaxLength(50);

            builder.Property(x => x.CodeSystem)
                .HasMaxLength(300);

            builder.Property(x => x.CodeValue)
                .HasMaxLength(150);

            builder.Property(x => x.CodeDisplay)
                .HasMaxLength(200);

            builder.Property(x => x.CodeText)
                .HasMaxLength(500);

            builder.Property(x => x.OnsetDateTime)
                .HasColumnType("datetimeoffset(3)");

            builder.Property(x => x.AbatementDateTime)
                .HasColumnType("datetimeoffset(3)");

            builder.Property(x => x.RecordedDate)
                .HasColumnType("datetimeoffset(3)");

            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.EncounterId);
        }
    }
}
