
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Identity;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class PetConfiguration : IEntityTypeConfiguration<Pet>
{
    public void Configure(EntityTypeBuilder<Pet> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Legacy properties: temporarily retained for data migration.
        builder.Property(p => p.Species)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(p => p.Breed)
            .HasMaxLength(100);

        // New relational properties.
        builder.Property(p => p.SpeciesId)
            .IsRequired(false);

        builder.Property(p => p.BreedId)
            .IsRequired(false);

        builder.HasOne<Species>()
            .WithMany()
            .HasForeignKey(p => p.SpeciesId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Breed>()
            .WithMany()
            .HasForeignKey(p => p.BreedId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.SpeciesId);
        builder.HasIndex(p => p.BreedId);

        builder.Property(p => p.Gender)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.Weight)
            .HasPrecision(6, 2);

        builder.Property(p => p.Color)
            .HasMaxLength(50);

        builder.Property(p => p.MicrochipNumber)
            .HasMaxLength(50);

        builder.Property(p => p.OwnerId)
            .IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.OwnerId);

        builder.HasIndex(p => p.MicrochipNumber)
            .IsUnique();

        builder.Property(p => p.IsActive)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .IsRequired();
    }
}
