namespace VetCare.Application.DTOs.Dashboard;

public class DashboardResponseDto
{
    public int ActiveOwners { get; set; }
    public int ActivePets { get; set; }
    public int TodayAppointments { get; set; }
    public int UpcomingAppointments { get; set; }
    public int TotalExaminations { get; set; }

    public List<UpcomingAppointmentDto> UpcomingAppointmentsList { get; set; } = [];

    public List<RecentExaminationDto> RecentExaminations { get; set; } = [];
}