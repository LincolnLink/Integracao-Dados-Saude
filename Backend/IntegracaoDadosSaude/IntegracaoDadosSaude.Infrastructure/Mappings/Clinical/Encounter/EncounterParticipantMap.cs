using IntegracaoDadosSaude.Domain.Entities.Clinical;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings.Clinical
{
    public class EncounterParticipantMap
            : IEntityTypeConfiguration<EncounterParticipant>
    {
        public void Configure(
            EntityTypeBuilder<EncounterParticipant> builder)
        {
            builder.ToTable("EncounterParticipant");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Encounter)
                .WithMany(x => x.Participants)
                .HasForeignKey(x => x.EncounterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Practitioner)
                .WithMany()
                .HasForeignKey(x => x.PractitionerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PractitionerRole)
                .WithMany()
                .HasForeignKey(x => x.PractitionerRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.PeriodStart)
                .HasColumnType("datetimeoffset(3)");

            builder.Property(x => x.PeriodEnd)
                .HasColumnType("datetimeoffset(3)");

            builder.HasIndex(x => x.EncounterId);
            builder.HasIndex(x => x.PractitionerId);
            builder.HasIndex(x => x.PractitionerRoleId);
        }
    }
}
