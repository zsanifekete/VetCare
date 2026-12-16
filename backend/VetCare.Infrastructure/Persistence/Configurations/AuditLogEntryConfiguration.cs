using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Domain.Entities;

namespace VetCare.Infrastructure.Persistence.Configurations;

public class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.ActorId)
            .HasMaxLength(450)
            .IsRequired();
        builder.Property(entry => entry.ActorName)
            .HasMaxLength(200)
            .IsRequired();
        builder.Property(entry => entry.Action)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(entry => entry.EntityType)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(entry => entry.EntityId)
            .HasMaxLength(450)
            .IsRequired();
        builder.Property(entry => entry.CreatedAt)
            .IsRequired();
        builder.HasIndex(entry => entry.CreatedAt);
        builder.HasIndex(entry => new { entry.EntityType, entry.EntityId });
    }
}
