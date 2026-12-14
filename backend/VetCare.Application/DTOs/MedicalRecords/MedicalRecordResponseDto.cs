
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.MedicalRecords;

public class MedicalRecordResponseDto
{
    public Guid Id { get; set; }

    public Guid PetId { get; set; }

    public MedicalRecordType RecordType { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; }

    public string CreatedByUserId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
