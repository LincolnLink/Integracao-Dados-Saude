using EncounterEntity = IntegracaoDadosSaude.Domain.Entities.Clinical.Encounter;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class EncounterMap : IEntityTypeConfiguration<EncounterEntity>
    {
        public void Configure(EntityTypeBuilder<EncounterEntity> builder)
        {
            builder.ToTable("Encounter");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Organization)
                .WithMany()
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.ClassSystem)
                .HasMaxLength(300);

            builder.Property(x => x.ClassCode)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.ClassDisplay)
                .HasMaxLength(200);

            builder.Property(x => x.PeriodStart)
                .HasColumnType("datetimeoffset(3)");

            builder.Property(x => x.PeriodEnd)
                .HasColumnType("datetimeoffset(3)");

            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.OrganizationId);
        }
    }
}
