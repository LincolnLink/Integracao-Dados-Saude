using IntegracaoDadosSaude.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntegracaoDadosSaude.Infrastructure.Mappings
{
    public class PractitionerRoleSpecialtyMap
         : IEntityTypeConfiguration<PractitionerRoleSpecialty>
    {
        public void Configure(
            EntityTypeBuilder<PractitionerRoleSpecialty> builder)
        {
            builder.ToTable("PractitionerRoleSpecialty");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.HasOne(x => x.PractitionerRole)
                .WithMany()
                .HasForeignKey(x => x.PractitionerRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.System)
                .HasMaxLength(300);

            builder.Property(x => x.Code)
                .HasMaxLength(150);

            builder.Property(x => x.Display)
                .HasMaxLength(200);

            builder.Property(x => x.Text)
                .HasMaxLength(500);

            builder.HasIndex(x => x.PractitionerRoleId);
        }
    }
}
