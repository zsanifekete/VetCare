
using VetCare.Domain.Enums;

namespace VetCare.Domain.Entities;

public class Vaccination
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid PetId { get; set; }

    public string VaccineName { get; set; } = string.Empty;

    public VaccinationType VaccinationType { get; set; }

    public DateTime AdministeredAt { get; set; }

    public DateTime? NextDueDate { get; set; }

    public string VeterinarianId { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
