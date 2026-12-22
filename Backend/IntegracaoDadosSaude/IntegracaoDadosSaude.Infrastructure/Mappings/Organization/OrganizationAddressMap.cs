using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class OrganizationAddressMap
          : IEntityTypeConfiguration<OrganizationAddress>
    {
        public void Configure(EntityTypeBuilder<OrganizationAddress> builder)
        {
            builder.ToTable("OrganizationAddress");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Organization)
                .WithMany(x => x.Address)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.PrimitiveCollection(x => x.Line)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.City)
                .HasMaxLength(150);

            builder.Property(x => x.State)
                .HasMaxLength(100);

            builder.Property(x => x.PostalCode)
                .HasMaxLength(30);

            builder.Property(x => x.Country)
                .HasMaxLength(100);

            builder.HasIndex(x => x.OrganizationId);
        }
    }
}
