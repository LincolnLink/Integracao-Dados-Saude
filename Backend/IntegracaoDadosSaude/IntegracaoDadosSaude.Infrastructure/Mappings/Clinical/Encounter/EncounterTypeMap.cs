using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical.Encounter
{
    public class EncounterTypeMap
        : IEntityTypeConfiguration<EncounterType>
    {
        public void Configure(EntityTypeBuilder<EncounterType> builder)
        {
            builder.ToTable("EncounterType");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Encounter)
                .WithMany(x => x.Type)
                .HasForeignKey(x => x.EncounterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.System)
                .HasMaxLength(300);

            builder.Property(x => x.Code)
                .HasMaxLength(150);

            builder.Property(x => x.Display)
                .HasMaxLength(200);

            builder.Property(x => x.Text)
                .HasMaxLength(500);

            builder.HasIndex(x => x.EncounterId);
        }
    }
}
