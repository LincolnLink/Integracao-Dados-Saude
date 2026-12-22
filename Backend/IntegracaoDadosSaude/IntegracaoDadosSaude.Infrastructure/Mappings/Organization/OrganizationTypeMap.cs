
using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class OrganizationTypeMap
        : IEntityTypeConfiguration<OrganizationType>
    {
        public void Configure(EntityTypeBuilder<OrganizationType> builder)
        {
            builder.ToTable("OrganizationType");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Organization)
                .WithMany(x => x.Type)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.System)
                .HasMaxLength(300);

            builder.Property(x => x.Code)
                .HasMaxLength(150);

            builder.Property(x => x.Display)
                .HasMaxLength(200);

            builder.Property(x => x.Text)
                .HasMaxLength(500);

            builder.HasIndex(x => x.OrganizationId);
        }
    }
}
