
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.MedicalRecords;

public class MedicalTimelineItemDto
{
    public Guid Id { get; set; }

    public Guid PetId { get; set; }

    public string EntryType { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ExaminationType? ExaminationType { get; set; }

    public MedicalRecordType? RecordType { get; set; }

    public string? VeterinarianId { get; set; }

    public string? CreatedByUserId { get; set; }
}
