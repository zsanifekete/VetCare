
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class SpeciesConfiguration : IEntityTypeConfiguration<Species>
{
    public void Configure(EntityTypeBuilder<Species> builder)
    {
        builder.HasKey(species => species.Id);

        builder.Property(species => species.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(species => species.IsActive)
            .IsRequired();

        builder.Property(species => species.CreatedAt)
            .IsRequired();

        builder.HasIndex(species => species.Name)
            .IsUnique();
    }
}
