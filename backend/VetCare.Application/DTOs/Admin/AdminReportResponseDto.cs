namespace VetCare.Application.DTOs.Admin;

public class AdminReportResponseDto
{
    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public int NewOwners { get; set; }

    public int NewPets { get; set; }

    public int Appointments { get; set; }

    public int ScheduledAppointments { get; set; }

    public int ConfirmedAppointments { get; set; }

    public int CompletedAppointments { get; set; }

    public int CancelledAppointments { get; set; }

    public int NoShowAppointments { get; set; }
}
