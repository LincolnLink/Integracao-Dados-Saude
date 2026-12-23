
using IntegracaoDadosSaude.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class AuditEventMap : IEntityTypeConfiguration<AuditEvent>
    {
        public void Configure(EntityTypeBuilder<AuditEvent> builder)
        {
            builder.ToTable("AuditEvents");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.TypeSystem)
                .IsRequired().HasMaxLength(300);

            builder.Property(x => x.TypeCode)
                .IsRequired().HasMaxLength(100);

            builder.Property(x => x.TypeDisplay).HasMaxLength(200);

            builder.Property(x => x.Action).HasMaxLength(10);
            builder.Property(x => x.Outcome).HasMaxLength(10);

            builder.Property(x => x.Recorded)
                .HasColumnType("datetimeoffset(3)")
                .IsRequired();

            builder.Property(x => x.SourceObserverReference)
                .IsRequired().HasMaxLength(500);

            builder.Property(x => x.SourceSite).HasMaxLength(200);

            builder.Property(x => x.RequestId).HasMaxLength(128);

            builder.HasIndex(x => x.RequestId);
            builder.HasIndex(x => x.Recorded);
        }
    }
}
