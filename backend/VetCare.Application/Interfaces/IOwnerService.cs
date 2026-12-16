using VetCare.Application.DTOs.Owners;

namespace VetCare.Application.Interfaces;

public interface IOwnerService
{
    Task<IReadOnlyList<OwnerListItemDto>> GetOwnersAsync();

    Task<OwnerResponseDto> InviteOwnerAsync(InviteOwnerRequestDto request);

    Task<OwnerResponseDto?> GetOwnerByIdAsync(string id);

    Task<OwnerResponseDto?> GetMyProfileAsync(string ownerId);

    Task<OwnerResponseDto?> UpdateOwnerAsync(
        string id,
        UpdateOwnerRequestDto request);

    Task<bool> DeactivateOwnerAsync(string id);

    Task<bool> ReactivateOwnerAsync(string id);

    Task<bool> DeleteDeactivatedOwnerAsync(string id);
}
