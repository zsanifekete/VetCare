namespace VetCare.Domain.Entities;

public class ClinicSettings
{
    public int Id { get; private set; } = 1;

    public string ClinicName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Website { get; set; } = string.Empty;

    public string OpeningHours { get; set; } = string.Empty;

    public string TimeZoneId { get; set; } = "Europe/Budapest";

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
