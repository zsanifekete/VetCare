
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Identity;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class ExaminationConfiguration : IEntityTypeConfiguration<Examination>
{
    public void Configure(EntityTypeBuilder<Examination> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.PetId)
            .IsRequired();

        builder.HasOne<Pet>()
            .WithMany()
            .HasForeignKey(e => e.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.VeterinarianId)
            .IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(e => e.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.ExaminationDate)
            .IsRequired();

        builder.Property(e => e.ExaminationType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(e => e.Diagnosis)
            .HasMaxLength(2000);

        builder.Property(e => e.Treatment)
            .HasMaxLength(2000);

        builder.Property(e => e.Notes)
            .HasMaxLength(4000);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.HasIndex(e => e.PetId);

        builder.HasIndex(e => e.VeterinarianId);

        builder.HasIndex(e => e.ExaminationDate);
    }
}
