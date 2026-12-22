using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class ProcedureMap : IEntityTypeConfiguration<Procedure>
    {
        public void Configure(EntityTypeBuilder<Procedure> builder)
        {
            builder.ToTable("Procedures");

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

            builder.Property(x => x.CodeSystem)
                .HasMaxLength(300);

            builder.Property(x => x.CodeValue)
                .HasMaxLength(150);

            builder.Property(x => x.CodeDisplay)
                .HasMaxLength(200);

            builder.Property(x => x.CodeText)
                .HasMaxLength(500);

            builder.Property(x => x.PerformedStart)
                .HasColumnType("datetimeoffset(3)");

            builder.Property(x => x.PerformedEnd)
                .HasColumnType("datetimeoffset(3)");

            builder.HasMany(x => x.ReasonConditions)
                .WithMany()
                .UsingEntity<Dictionary<string, object>>(
                    "ProcedureReasonCondition",
                    right => right.HasOne<Condition>()
                        .WithMany()
                        .HasForeignKey("ConditionId")
                        .OnDelete(DeleteBehavior.Restrict),
                    left => left.HasOne<Procedure>()
                        .WithMany()
                        .HasForeignKey("ProcedureId")
                        .OnDelete(DeleteBehavior.Restrict),
                    join =>
                    {
                        join.ToTable("ProcedureReasonCondition");
                        join.HasKey("ProcedureId", "ConditionId");
                    });

            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.EncounterId);
        }
    }
}
