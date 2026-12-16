using VetCare.Application.DTOs.Pets;

namespace VetCare.Application.Interfaces;

public interface IPetService
{
    Task<PetResponseDto> CreatePetAsync(
        CreatePetRequestDto request,
        string ownerId);

    Task<IReadOnlyList<PetResponseDto>> GetPetsAsync(
        string? ownerId,
        bool includeInactive = false);

    Task<PetResponseDto?> GetPetByIdAsync(
        Guid id,
        string? ownerId,
        bool includeInactive = false);

    Task<PetResponseDto?> UpdatePetAsync(
        Guid id,
        UpdatePetRequestDto request,
        string? ownerId,
        bool includeInactive = false);

    Task<bool> DeactivatePetAsync(
        Guid id,
        string? ownerId);

    Task<bool> ReactivatePetAsync(Guid id);
}