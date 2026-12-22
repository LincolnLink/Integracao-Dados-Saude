using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PatientMap : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Active)
                .IsRequired(false);

            builder.Property(x => x.Gender)
                .HasMaxLength(10);

            builder.Property(x => x.BirthDate)
                .HasColumnType("date");

            builder.Property(x => x.CreatedAt)
                .IsRequired();
        }
    }
}
