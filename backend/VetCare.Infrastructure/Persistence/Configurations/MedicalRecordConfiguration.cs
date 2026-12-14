
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class MedicalRecordConfiguration
    : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.HasKey(record => record.Id);

        builder.Property(record => record.PetId)
            .IsRequired();

        builder.Property(record => record.RecordType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(record => record.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(record => record.Description)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(record => record.RecordedAt)
            .IsRequired();

        builder.Property(record => record.CreatedByUserId)
            .IsRequired();

        builder.Property(record => record.CreatedAt)
            .IsRequired();

        builder.Property(record => record.UpdatedAt);

        builder.HasOne<Pet>()
            .WithMany()
            .HasForeignKey(record => record.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<VetCare.Infrastructure.Identity.ApplicationUser>()
            .WithMany()
            .HasForeignKey(record => record.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(record => record.PetId);
        builder.HasIndex(record => record.RecordedAt);
        builder.HasIndex(record => new
        {
            record.PetId,
            record.RecordedAt
        });
    }
}
