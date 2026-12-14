
using VetCare.Domain.Enums;

namespace VetCare.Application.DTOs.Appointments;

public class UpdateAppointmentStatusRequestDto
{
    public AppointmentStatus Status { get; set; }
}
