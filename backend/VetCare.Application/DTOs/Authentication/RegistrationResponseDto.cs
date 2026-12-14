namespace VetCare.Application.DTOs.Authentication;

public class RegistrationResponseDto
{
    public string Email { get; set; } = string.Empty;
    public bool RequiresEmailConfirmation { get; set; } = true;
}
