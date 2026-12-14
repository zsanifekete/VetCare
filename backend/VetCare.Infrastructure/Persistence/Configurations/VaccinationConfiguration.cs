
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Identity;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class VaccinationConfiguration
    : IEntityTypeConfiguration<Vaccination>
{
    public void Configure(EntityTypeBuilder<Vaccination> builder)
    {
        builder.HasKey(vaccination => vaccination.Id);

        builder.Property(vaccination => vaccination.PetId)
            .IsRequired();

        builder.Property(vaccination => vaccination.VaccineName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(vaccination => vaccination.VaccinationType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(vaccination => vaccination.AdministeredAt)
            .IsRequired();

        builder.Property(vaccination => vaccination.NextDueDate);

        builder.Property(vaccination => vaccination.VeterinarianId)
            .IsRequired();

        builder.Property(vaccination => vaccination.Notes)
            .HasMaxLength(4000);

        builder.Property(vaccination => vaccination.CreatedAt)
            .IsRequired();

        builder.Property(vaccination => vaccination.UpdatedAt);

        builder.HasOne<Pet>()
            .WithMany()
            .HasForeignKey(vaccination => vaccination.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(vaccination => vaccination.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(vaccination => vaccination.PetId);
        builder.HasIndex(vaccination => vaccination.AdministeredAt);
        builder.HasIndex(vaccination => vaccination.NextDueDate);

        builder.HasIndex(vaccination => new
        {
            vaccination.PetId,
            vaccination.NextDueDate
        });
    }
}
