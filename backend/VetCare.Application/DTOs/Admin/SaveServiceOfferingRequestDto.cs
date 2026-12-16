namespace VetCare.Application.DTOs.Admin;

public class SaveServiceOfferingRequestDto
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public decimal Price { get; set; }
}
