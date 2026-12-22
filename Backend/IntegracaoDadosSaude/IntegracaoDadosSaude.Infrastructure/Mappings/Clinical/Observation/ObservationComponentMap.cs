
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class ObservationComponentMap
        : IEntityTypeConfiguration<ObservationComponent>
    {
        public void Configure(
            EntityTypeBuilder<ObservationComponent> builder)
        {
            builder.ToTable("ObservationComponents");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Observation)
                .WithMany(x => x.Components)
                .HasForeignKey(x => x.ObservationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.CodeSystem).HasMaxLength(300);
            builder.Property(x => x.CodeValue).HasMaxLength(150);
            builder.Property(x => x.CodeDisplay).HasMaxLength(200);
            builder.Property(x => x.CodeText).HasMaxLength(500);

            builder.Property(x => x.QuantityValue)
                .HasPrecision(38, 18);

            builder.Property(x => x.QuantityUnit).HasMaxLength(100);
            builder.Property(x => x.QuantitySystem).HasMaxLength(300);
            builder.Property(x => x.QuantityCode).HasMaxLength(100);

            builder.HasIndex(x => x.ObservationId);
        }
    }
}
