using VetCare.Application.DTOs.Authentication;

namespace VetCare.Application.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(
        TokenUserDto user,
        IList<string> roles);
}