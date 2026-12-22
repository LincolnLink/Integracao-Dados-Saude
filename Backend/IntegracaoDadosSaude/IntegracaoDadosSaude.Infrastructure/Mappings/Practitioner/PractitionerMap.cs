using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PractitionerMap : IEntityTypeConfiguration<Practitioner>
    {
        public void Configure(EntityTypeBuilder<Practitioner> builder)
        {
            builder.ToTable("Practitioner");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Active)
                .IsRequired(false);

            builder.Property(x => x.Gender)
                .HasMaxLength(10)
                .IsRequired(false);

            builder.Property(x => x.CreatedAt)
                .IsRequired();
        }
    }
}
