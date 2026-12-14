
using VetCare.Domain.Enums;

namespace VetCare.Domain.Entities;

public class Appointment
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid PetId { get; set; }

    public string VeterinarianId { get; set; } = string.Empty;

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    public AppointmentType AppointmentType { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    public string? Reason { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
