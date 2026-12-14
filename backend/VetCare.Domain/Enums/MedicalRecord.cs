
using VetCare.Domain.Enums;

namespace VetCare.Domain.Entities;

public class MedicalRecord
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid PetId { get; set; }

    public MedicalRecordType RecordType { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public string CreatedByUserId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
