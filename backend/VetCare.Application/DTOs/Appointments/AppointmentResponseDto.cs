
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Appointments;

public class AppointmentResponseDto
{
    public Guid Id { get; set; }

    public Guid PetId { get; set; }

    public string VeterinarianId { get; set; } = string.Empty;

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    public AppointmentType AppointmentType { get; set; }

    public AppointmentStatus Status { get; set; }

    public string? Reason { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
