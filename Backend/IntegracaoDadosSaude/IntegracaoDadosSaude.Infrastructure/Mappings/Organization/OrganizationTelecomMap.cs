using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class OrganizationTelecomMap
         : IEntityTypeConfiguration<OrganizationTelecom>
    {
        public void Configure(EntityTypeBuilder<OrganizationTelecom> builder)
        {
            builder.ToTable("OrganizationTelecom");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Organization)
                .WithMany(x => x.Telecom)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.System)
                .HasMaxLength(30);

            builder.Property(x => x.Value)
                .HasMaxLength(300);

            builder.Property(x => x.Use)
                .HasMaxLength(30);

            builder.HasIndex(x => x.OrganizationId);
        }
    }
}
