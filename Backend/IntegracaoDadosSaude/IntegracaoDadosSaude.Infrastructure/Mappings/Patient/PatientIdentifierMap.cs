using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PatientIdentifierMap
        : IEntityTypeConfiguration<PatientIdentifier>
    {
        public void Configure(EntityTypeBuilder<PatientIdentifier> builder)
        {
            builder.ToTable("PatientIdentifier");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.System)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Value)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasOne(x => x.Patient)
                .WithMany(x => x.Identifier)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.System,
                x.Value
            });

            builder.HasIndex(x => x.PatientId);
        }
    }
}
