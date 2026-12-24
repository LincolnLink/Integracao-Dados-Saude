using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class ImportHistoryMap
        : IEntityTypeConfiguration<ImportHistory>
    {
        public void Configure(EntityTypeBuilder<ImportHistory> builder)
        {
            builder.ToTable("ImportHistory");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.FileName)
                .IsRequired()
                .HasMaxLength(260);

            builder.Property(x => x.SourceBundleId)
                .HasMaxLength(64);

            builder.Property(x => x.FileHash)
                .HasColumnType("char(64)");

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasColumnType("varchar(16)")
                .IsRequired();

            builder.Property(x => x.InsertedCount)
                .IsRequired();

            builder.Property(x => x.IgnoredCount)
                .IsRequired();

            builder.Property(x => x.RejectedCount)
                .IsRequired();

            builder.Property(x => x.ErrorMessage)
                .HasMaxLength(2000);

            builder.Property(x => x.CreatedAt)
                .HasColumnType("datetime2(3)")
                .IsRequired();

            builder.HasIndex(x => x.FileHash);

            builder.Property(x => x.ExecutionId)
                .IsRequired();

            builder.Property(x => x.DurationMs)
                .HasColumnType("bigint");

            builder.HasIndex(x => x.ExecutionId);
        }
    }
}
