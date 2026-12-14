
using VetCare.Application.DTOs.Species;

namespace VetCare.Application.Interfaces;

public interface IBreedService
{
    Task<IReadOnlyList<BreedResponseDto>> GetBreedsAsync(
        Guid? speciesId);

    Task<BreedResponseDto?> GetBreedByIdAsync(Guid id);

    Task<BreedResponseDto> CreateBreedAsync(
        CreateBreedRequestDto request);

    Task<bool> DeactivateBreedAsync(Guid id);
}
