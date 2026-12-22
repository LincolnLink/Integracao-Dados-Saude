using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class EncounterReasonCodeMap
         : IEntityTypeConfiguration<EncounterReasonCode>
    {
        public void Configure(EntityTypeBuilder<EncounterReasonCode> builder)
        {
            builder.ToTable("EncounterReasonCode");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Encounter)
                .WithMany(x => x.ReasonCode)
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
