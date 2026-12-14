
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Appointments;

public class UpdateAppointmentRequestDto
{
    public string VeterinarianId { get; set; } = string.Empty;

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    public AppointmentType AppointmentType { get; set; }

    public string? Reason { get; set; }

    public string? Notes { get; set; }
}
