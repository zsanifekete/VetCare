using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class ServiceOfferingConfiguration : IEntityTypeConfiguration<ServiceOffering>
{
    public void Configure(EntityTypeBuilder<ServiceOffering> builder)
    {
        builder.HasKey(service => service.Id);
        builder.Property(service => service.Name)
            .HasMaxLength(120)
            .IsRequired();
        builder.Property(service => service.Description)
            .HasMaxLength(1000)
            .IsRequired();
        builder.Property(service => service.DurationMinutes)
            .IsRequired();
        builder.Property(service => service.Price)
            .HasPrecision(10, 2)
            .IsRequired();
        builder.Property(service => service.IsActive)
            .IsRequired();
        builder.Property(service => service.CreatedAt)
            .IsRequired();
        builder.HasIndex(service => service.Name)
            .IsUnique();
        builder.HasIndex(service => service.IsActive);
    }
}
