using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PatientConsentMap : IEntityTypeConfiguration<PatientConsent>
    {
        public void Configure(EntityTypeBuilder<PatientConsent> builder)
        {
            builder.ToTable("PatientConsents");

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

            builder.Property(x => x.IsGranted)
                .IsRequired();

            builder.Property(x => x.GrantedAt)
                .IsRequired();

            builder.Property(x => x.RevokedAt)
                .IsRequired(false);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.PatientId,
                x.OrganizationId
            });
        }
    }
}
