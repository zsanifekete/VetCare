
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Identity;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.PetId)
            .IsRequired();

        builder.Property(a => a.VeterinarianId)
            .IsRequired();

        builder.Property(a => a.StartAt)
            .IsRequired();

        builder.Property(a => a.EndAt)
            .IsRequired();

        builder.Property(a => a.AppointmentType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.Reason)
            .HasMaxLength(1000);

        builder.Property(a => a.Notes)
            .HasMaxLength(4000);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.HasOne<Pet>()
            .WithMany()
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(a => a.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.PetId);

        builder.HasIndex(a => a.VeterinarianId);

        builder.HasIndex(a => a.StartAt);

        builder.HasIndex(a => a.Status);
    }
}
