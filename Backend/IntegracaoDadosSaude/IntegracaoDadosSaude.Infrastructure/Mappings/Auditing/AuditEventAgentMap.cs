
using IntegracaoDadosSaude.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class AuditEventAgentMap
        : IEntityTypeConfiguration<AuditEventAgent>
    {
        public void Configure(EntityTypeBuilder<AuditEventAgent> builder)
        {
            builder.ToTable("AuditEventAgents");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.HasOne(x => x.AuditEvent)
                .WithMany(x => x.Agents)
                .HasForeignKey(x => x.AuditEventId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.WhoReference).HasMaxLength(500);
            builder.Property(x => x.AltId).HasMaxLength(200);
            builder.Property(x => x.Name).HasMaxLength(200);

            builder.Property(x => x.Requestor).IsRequired();

            builder.Property(x => x.TypeSystem).HasMaxLength(300);
            builder.Property(x => x.TypeCode).HasMaxLength(100);
            builder.Property(x => x.TypeDisplay).HasMaxLength(200);

            builder.HasIndex(x => x.AuditEventId);
        }
    }
}
