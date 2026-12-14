
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Vaccinations;

public class UpdateVaccinationRequestDto
{
    public string VaccineName { get; set; } = string.Empty;

    public VaccinationType VaccinationType { get; set; }

    public DateTime AdministeredAt { get; set; }

    public DateTime? NextDueDate { get; set; }

    public string? Notes { get; set; }
}
