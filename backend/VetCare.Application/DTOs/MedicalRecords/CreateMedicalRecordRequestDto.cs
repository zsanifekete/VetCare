
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.MedicalRecords;

public class CreateMedicalRecordRequestDto
{
    public Guid PetId { get; set; }

    public MedicalRecordType RecordType { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; }
}
