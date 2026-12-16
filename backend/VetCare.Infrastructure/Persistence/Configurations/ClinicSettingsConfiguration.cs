using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class ClinicSettingsConfiguration : IEntityTypeConfiguration<ClinicSettings>
{
    public void Configure(EntityTypeBuilder<ClinicSettings> builder)
    {
        builder.HasKey(settings => settings.Id);
        builder.Property(settings => settings.Id)
            .ValueGeneratedNever();
        builder.Property(settings => settings.ClinicName)
            .HasMaxLength(160)
            .IsRequired();
        builder.Property(settings => settings.Address)
            .HasMaxLength(500)
            .IsRequired();
        builder.Property(settings => settings.PhoneNumber)
            .HasMaxLength(40)
            .IsRequired();
        builder.Property(settings => settings.Email)
            .HasMaxLength(254)
            .IsRequired();
        builder.Property(settings => settings.Website)
            .HasMaxLength(300)
            .IsRequired();
        builder.Property(settings => settings.OpeningHours)
            .HasMaxLength(1000)
            .IsRequired();
        builder.Property(settings => settings.TimeZoneId)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(settings => settings.UpdatedAt)
            .IsRequired();
    }
}
