
using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class ObservationMap : IEntityTypeConfiguration<Observation>
    {
        public void Configure(EntityTypeBuilder<Observation> builder)
        {
            builder.ToTable("Observations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Encounter)
                .WithMany()
                .HasForeignKey(x => x.EncounterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.CategorySystem).HasMaxLength(300);
            builder.Property(x => x.CategoryCode).HasMaxLength(100);
            builder.Property(x => x.CategoryDisplay).HasMaxLength(200);

            builder.Property(x => x.CodeSystem).HasMaxLength(300);
            builder.Property(x => x.CodeValue).HasMaxLength(150);
            builder.Property(x => x.CodeDisplay).HasMaxLength(200);
            builder.Property(x => x.CodeText).HasMaxLength(500);

            builder.Property(x => x.QuantityValue)
                .HasPrecision(38, 18);

            builder.Property(x => x.QuantityUnit).HasMaxLength(100);
            builder.Property(x => x.QuantitySystem).HasMaxLength(300);
            builder.Property(x => x.QuantityCode).HasMaxLength(100);

            builder.Property(x => x.ValueConceptSystem).HasMaxLength(300);
            builder.Property(x => x.ValueConceptCode).HasMaxLength(150);
            builder.Property(x => x.ValueConceptDisplay).HasMaxLength(200);
            builder.Property(x => x.ValueConceptText).HasMaxLength(500);

            builder.Property(x => x.ValueString)
                .HasMaxLength(2000);

            builder.Property(x => x.EffectiveDateTime)
                .HasColumnType("datetimeoffset(3)");

            builder.Property(x => x.Issued)
                .HasColumnType("datetimeoffset(3)");

            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.EncounterId);
        }
    }
}
