using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IntegracaoDadosSaude.Domain.Entities;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PatientNameMap : IEntityTypeConfiguration<PatientName>
    {
        public void Configure(EntityTypeBuilder<PatientName> builder)
        {
            builder.ToTable("PatientName");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Patient)
                .WithMany(x => x.Name)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Use)
                .HasMaxLength(30);

            builder.Property(x => x.Text)
                .HasMaxLength(300);

            builder.Property(x => x.Family)
                .HasMaxLength(200);

            builder.PrimitiveCollection(x => x.Given)
                .HasColumnType("nvarchar(max)");

            builder.HasIndex(x => x.PatientId);

            builder.PrimitiveCollection(x => x.Prefix)
                .HasColumnType("nvarchar(max)");

            builder.PrimitiveCollection(x => x.Suffix)
                .HasColumnType("nvarchar(max)");
        }
    }
}
