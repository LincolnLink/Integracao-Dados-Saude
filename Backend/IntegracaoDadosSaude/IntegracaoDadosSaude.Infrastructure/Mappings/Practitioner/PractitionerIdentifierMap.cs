using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PractitionerIdentifierMap
        : IEntityTypeConfiguration<PractitionerIdentifier>
    {
        public void Configure(
            EntityTypeBuilder<PractitionerIdentifier> builder)
        {
            builder.ToTable("PractitionerIdentifier");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.System)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(x => x.Value)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasOne(x => x.Practitioner)
                .WithMany(x => x.Identifier)
                .HasForeignKey(x => x.PractitionerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.PractitionerId);

            builder.HasIndex(x => new
            {
                x.System,
                x.Value
            }).IsUnique();
        }
    }
}
