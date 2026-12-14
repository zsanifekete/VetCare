
using VetCare.Application.DTOs.Users;

namespace VetCare.Application.Interfaces;

public interface IUserService
{
    Task<UserProfileDto?> GetCurrentUserProfileAsync(string userId);

    Task<IReadOnlyList<StaffDirectoryItemDto>> GetVeterinariansAsync();

    Task<IReadOnlyList<UserProfileDto>> GetStaffAsync();

    Task<StaffInvitationResponseDto> InviteStaffAsync(
        CreateStaffInvitationRequestDto request);

    Task<bool> DeactivateStaffAsync(string userId);

    Task<bool> DeleteDeactivatedStaffAsync(string userId);
}
