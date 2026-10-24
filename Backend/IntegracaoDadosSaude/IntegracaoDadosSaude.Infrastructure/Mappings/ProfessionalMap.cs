using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class ProfessionalMap : IEntityTypeConfiguration<Professional>
    {
        public void Configure(EntityTypeBuilder<Professional> builder)
        {
            builder.ToTable("Professionals");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.CouncilType)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.RegistrationNumber)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.RegistrationState)
                .IsRequired()
                .HasMaxLength(2);

            builder.Property(x => x.Specialty)
                .HasMaxLength(150);

            builder.HasIndex(x => new
            {
                x.CouncilType,
                x.RegistrationNumber,
                x.RegistrationState
            }).IsUnique();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            // Relacionamento N:N com Organization
            builder.HasMany(x => x.Organizations)
                .WithMany(x => x.Professionals)
                .UsingEntity(j => j.ToTable("ProfessionalOrganizations"));
        }
    }
}
