
using VetCare.Domain.Enums;

namespace VetCare.Domain.Entities;

public class Examination
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid PetId { get; set; }

    public string VeterinarianId { get; set; } = string.Empty;

    public DateTime ExaminationDate { get; set; }

    public ExaminationType ExaminationType { get; set; }

    public string? Diagnosis { get; set; }

    public string? Treatment { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
