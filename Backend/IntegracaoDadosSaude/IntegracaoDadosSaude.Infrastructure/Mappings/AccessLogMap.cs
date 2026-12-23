
using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class AccessLogMap : IEntityTypeConfiguration<AccessLog>
    {
        public void Configure(EntityTypeBuilder<AccessLog> builder)
        {
            builder.ToTable("AccessLogs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.HasOne(x => x.Patient)
                .WithMany()
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Practitioner)
                .WithMany()
                .HasForeignKey(x => x.PractitionerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Organization)
                .WithMany()
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Action)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.ResourceType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.ResourceId)
                .IsRequired(false);

            builder.Property(x => x.Outcome)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.OccurredAt)
                .HasColumnType("datetimeoffset(3)")
                .IsRequired();

            builder.HasIndex(x => x.ActorUserId);
            builder.HasIndex(x => x.PatientId);
            builder.HasIndex(x => x.PractitionerId);
            builder.HasIndex(x => x.OrganizationId);
            builder.HasIndex(x => x.OccurredAt);

            builder.Property(x => x.ActorRole)
                .HasMaxLength(50);

            builder.Property(x => x.RequestId)
                .IsRequired()
                .HasMaxLength(128);

            builder.HasIndex(x => x.RequestId);
        }
    }
}
