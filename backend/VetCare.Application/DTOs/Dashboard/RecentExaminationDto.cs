
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Dashboard;

public class RecentExaminationDto
{
    public Guid Id { get; set; }

    public Guid PetId { get; set; }

    public string PetName { get; set; } = string.Empty;

    public string VeterinarianName { get; set; } = string.Empty;

    public DateTime ExaminationDate { get; set; }

    public ExaminationType ExaminationType { get; set; }

    public string? Diagnosis { get; set; }

    public string? Treatment { get; set; }
}
