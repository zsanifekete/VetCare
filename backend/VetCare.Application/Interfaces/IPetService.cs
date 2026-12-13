using VetCare.Application.DTOs.Pets;

namespace VetCare.Application.Interfaces;

public interface IPetService
{
    Task<PetResponseDto> CreatePetAsync(
        CreatePetRequestDto request,
        string ownerId);

    Task<IReadOnlyList<PetResponseDto>> GetPetsAsync(
        string? ownerId);

    Task<PetResponseDto?> GetPetByIdAsync(
        Guid id,
        string? ownerId);

    Task<PetResponseDto?> UpdatePetAsync(
        Guid id,
        UpdatePetRequestDto request,
        string? ownerId);

    Task<bool> DeactivatePetAsync(
        Guid id,
        string? ownerId);
}