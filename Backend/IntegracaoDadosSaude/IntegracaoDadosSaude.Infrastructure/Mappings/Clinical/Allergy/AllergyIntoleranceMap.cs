using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class AllergyIntoleranceMap : IEntityTypeConfiguration<AllergyIntolerance>
    {
        public void Configure(EntityTypeBuilder<AllergyIntolerance> builder)
        {
            builder.ToTable("AllergyIntolerances");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.ClinicalStatusSystem)
                .HasMaxLength(300);

            builder.Property(x => x.ClinicalStatusCode)
                .HasMaxLength(50);

            builder.Property(x => x.VerificationStatusSystem)
                .HasMaxLength(300);

            builder.Property(x => x.VerificationStatusCode)
                .HasMaxLength(50);

            builder.Property(x => x.Type)
                .HasMaxLength(30);

            builder.PrimitiveCollection(x => x.Category)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.Criticality)
                .HasMaxLength(30);

            builder.Property(x => x.CodeSystem)
                .HasMaxLength(300);

            builder.Property(x => x.CodeValue)
                .HasMaxLength(150);

            builder.Property(x => x.CodeDisplay)
                .HasMaxLength(200);

            builder.Property(x => x.CodeText)
                .HasMaxLength(500);

            builder.Property(x => x.RecordedDate)
                .HasColumnType("datetimeoffset(3)");

            builder.HasIndex(x => x.PatientId);
        }
    }
}
