
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Vaccinations;

public class VaccinationResponseDto
{
    public Guid Id { get; set; }

    public Guid PetId { get; set; }

    public string VaccineName { get; set; } = string.Empty;

    public VaccinationType VaccinationType { get; set; }

    public DateTime AdministeredAt { get; set; }

    public DateTime? NextDueDate { get; set; }

    public string VeterinarianId { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
