using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PractitionerNameMap
        : IEntityTypeConfiguration<PractitionerName>
    {
        public void Configure(EntityTypeBuilder<PractitionerName> builder)
        {
            builder.ToTable("PractitionerName");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Practitioner)
                .WithMany(x => x.Name)
                .HasForeignKey(x => x.PractitionerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Use)
                .HasMaxLength(30);

            builder.Property(x => x.Text)
                .HasMaxLength(300);

            builder.Property(x => x.Family)
                .HasMaxLength(200);

            builder.PrimitiveCollection(x => x.Given)
                .HasColumnType("nvarchar(max)");

            builder.PrimitiveCollection(x => x.Prefix)
                .HasColumnType("nvarchar(max)");

            builder.PrimitiveCollection(x => x.Suffix)
                .HasColumnType("nvarchar(max)");

            builder.HasIndex(x => x.PractitionerId);
        }
    }
}
