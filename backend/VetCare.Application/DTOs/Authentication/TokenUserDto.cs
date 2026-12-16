namespace VetCare.Application.DTOs.Authentication;

public class TokenUserDto
{
    public string Id { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string SecurityStamp { get; set; } = string.Empty;
}