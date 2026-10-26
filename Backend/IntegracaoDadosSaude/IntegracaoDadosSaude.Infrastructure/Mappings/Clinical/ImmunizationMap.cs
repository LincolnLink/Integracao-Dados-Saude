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

            builder.HasOne(x => x.Practitioner)
                .WithMany()
                .HasForeignKey(x => x.ProfessionalId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Organization)
                .WithMany()
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.VaccineName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Dose)
                .HasMaxLength(50);

            builder.Property(x => x.LotNumber)
                .HasMaxLength(100);

            builder.Property(x => x.AdministeredAt)
                .IsRequired();

            builder.Property(x => x.RecordedAt)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasIndex(x => x.PatientId);

            builder.HasIndex(x => x.ProfessionalId);

            builder.HasIndex(x => x.OrganizationId);
        }
    }
}
