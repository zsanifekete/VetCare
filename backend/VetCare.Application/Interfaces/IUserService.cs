
using VetCare.Application.DTOs.Users;

namespace VetCare.Application.Interfaces;

public interface IUserService
{
    Task<UserProfileDto?> GetCurrentUserProfileAsync(string userId);
}
