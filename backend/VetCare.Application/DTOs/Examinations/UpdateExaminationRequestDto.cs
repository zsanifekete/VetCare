
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Examinations;

public class UpdateExaminationRequestDto
{
    public DateTime ExaminationDate { get; set; }

    public ExaminationType ExaminationType { get; set; }

    public string? Diagnosis { get; set; }

    public string? Treatment { get; set; }

    public string? Notes { get; set; }
}
