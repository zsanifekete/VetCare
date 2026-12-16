
using VetCare.Application.DTOs.Users;

namespace VetCare.Application.Interfaces;

public interface IUserService
{
    Task<UserProfileDto?> GetCurrentUserProfileAsync(string userId);

    Task<IReadOnlyList<StaffDirectoryItemDto>> GetVeterinariansAsync();

    Task<IReadOnlyList<UserProfileDto>> GetStaffAsync();

    Task<StaffInvitationResponseDto> InviteStaffAsync(
        CreateStaffInvitationRequestDto request);

    Task<StaffInvitationResponseDto?> ResendStaffInvitationAsync(string userId);

    Task<bool> UpdateStaffRoleAsync(string userId, string role);

    Task<bool> DeactivateStaffAsync(string userId);

    Task<bool> ReactivateStaffAsync(string userId);

    Task<bool> DeleteDeactivatedStaffAsync(string userId);
}
