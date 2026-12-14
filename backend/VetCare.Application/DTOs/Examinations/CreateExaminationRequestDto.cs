
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Examinations;

public class CreateExaminationRequestDto
{
    public Guid PetId { get; set; }

    public DateTime ExaminationDate { get; set; }

    public ExaminationType ExaminationType { get; set; }

    public string? Diagnosis { get; set; }

    public string? Treatment { get; set; }

    public string? Notes { get; set; }
}
