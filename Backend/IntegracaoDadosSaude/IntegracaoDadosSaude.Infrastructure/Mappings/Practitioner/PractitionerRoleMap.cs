using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PractitionerRoleMap
        : IEntityTypeConfiguration<PractitionerRole>
    {
        public void Configure(
            EntityTypeBuilder<PractitionerRole> builder)
        {
            builder.ToTable("PractitionerRole");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Active)
                .IsRequired();

            // Profissional vinculado
            builder.HasOne(x => x.Practitioner)
                .WithMany(x => x.PractitionerRoles)
                .HasForeignKey(x => x.PractitionerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Organização vinculada
            builder.HasOne(x => x.Organization)
                .WithMany(x => x.PractitionerRoles)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.PractitionerId,
                x.OrganizationId
            });

            builder.HasIndex(x => x.OrganizationId);
        }
    }
}
