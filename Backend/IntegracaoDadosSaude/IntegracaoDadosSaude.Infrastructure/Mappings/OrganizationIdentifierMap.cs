using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class OrganizationIdentifierMap : IEntityTypeConfiguration<OrganizationIdentifier>
    {
        public void Configure(EntityTypeBuilder<OrganizationIdentifier> builder)
        {
            builder.ToTable("OrganizationIdentifier");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.OrganizationId)
                .IsRequired();

            builder.Property(x => x.System)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Value)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(x => new { x.System, x.Value })
                .IsUnique();
        }
    }
}
