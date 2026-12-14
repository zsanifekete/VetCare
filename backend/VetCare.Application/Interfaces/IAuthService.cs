
using VetCare.Application.DTOs.Authentication;

namespace VetCare.Application.Interfaces;

public interface IAuthService
{
    Task<RegistrationResponseDto> RegisterAsync(RegisterRequestDto request);

    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);

    Task<bool> ConfirmEmailAsync(string email, string token);

    Task ResendEmailConfirmationAsync(string email);

    Task<bool> CompleteInvitationAsync(CompleteInvitationRequestDto request);
}
