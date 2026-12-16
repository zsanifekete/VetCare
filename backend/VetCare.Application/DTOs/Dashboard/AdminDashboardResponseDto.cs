namespace VetCare.Application.DTOs.Dashboard;

public class AdminDashboardResponseDto
{
    public int ActiveOwners { get; set; }

    public int ActivePets { get; set; }

    public int TodayAppointments { get; set; }

    public int UpcomingAppointments { get; set; }

    public List<UpcomingAppointmentDto> UpcomingAppointmentsList { get; set; } = [];
}
