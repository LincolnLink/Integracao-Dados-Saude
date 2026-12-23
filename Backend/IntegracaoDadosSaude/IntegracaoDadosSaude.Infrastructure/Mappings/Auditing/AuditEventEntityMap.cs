
using IntegracaoDadosSaude.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class AuditEventEntityMap
        : IEntityTypeConfiguration<AuditEventEntity>
    {
        public void Configure(EntityTypeBuilder<AuditEventEntity> builder)
        {
            builder.ToTable("AuditEventEntities");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.HasOne(x => x.AuditEvent)
                .WithMany(x => x.Entities)
                .HasForeignKey(x => x.AuditEventId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.WhatReference).HasMaxLength(500);
            builder.Property(x => x.Name).HasMaxLength(200);
            builder.Property(x => x.Description).HasMaxLength(1000);

            builder.HasIndex(x => x.AuditEventId);
        }
    }
}
