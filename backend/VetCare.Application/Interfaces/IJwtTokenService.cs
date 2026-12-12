
using VetCare.Application.DTOs.Authentication;

namespace VetCare.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(
        TokenUserDto user,
        IList<string> roles);
}
