using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class MedicationRequestMap
        : IEntityTypeConfiguration<MedicationRequest>
    {
        public void Configure(
            EntityTypeBuilder<MedicationRequest> builder)
        {
            builder.ToTable("MedicationRequests");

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

            builder.HasOne(x => x.RequesterPractitioner)
                .WithMany()
                .HasForeignKey(x => x.RequesterPractitionerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.Intent)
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

            builder.Property(x => x.AuthoredOn)
                .HasColumnType("datetimeoffset(3)");

            builder.Property(x => x.DosageInstructionJson)
                .HasColumnType("nvarchar(max)");

            builder.HasMany(x => x.ReasonConditions)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "MedicationRequestReasonCondition",
                    right => right.HasOne<Condition>()
                        .WithMany()
                        .HasForeignKey("ConditionId")
                        .OnDelete(DeleteBehavior.Restrict),
                    left => left.HasOne<MedicationRequest>()
                        .WithMany()
                        .HasForeignKey("MedicationRequestId")
                        .OnDelete(DeleteBehavior.Restrict),
                    join =>
                    {
                        join.ToTable("MedicationRequestReasonCondition");

                        join.HasKey(
                            "MedicationRequestId",
                            "ConditionId");
                    });

            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.EncounterId);
            builder.HasIndex(x => x.RequesterPractitionerId);
        }
    }
}
