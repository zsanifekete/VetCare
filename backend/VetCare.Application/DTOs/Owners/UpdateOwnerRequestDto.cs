namespace VetCare.Application.DTOs.Owners;

public class UpdateOwnerRequestDto
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }
}