
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Examinations;

public class ExaminationResponseDto
{
    public Guid Id { get; set; }

    public Guid PetId { get; set; }

    public string VeterinarianId { get; set; } = string.Empty;

    public DateTime ExaminationDate { get; set; }

    public ExaminationType ExaminationType { get; set; }

    public string? Diagnosis { get; set; }

    public string? Treatment { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
