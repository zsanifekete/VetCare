
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class BreedConfiguration : IEntityTypeConfiguration<Breed>
{
    public void Configure(EntityTypeBuilder<Breed> builder)
    {
        builder.HasKey(breed => breed.Id);

        builder.Property(breed => breed.SpeciesId)
            .IsRequired();

        builder.Property(breed => breed.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(breed => breed.IsActive)
            .IsRequired();

        builder.Property(breed => breed.CreatedAt)
            .IsRequired();

        builder.HasOne<Species>()
            .WithMany()
            .HasForeignKey(breed => breed.SpeciesId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(breed => new
        {
            breed.SpeciesId,
            breed.Name
        }).IsUnique();
    }
}
