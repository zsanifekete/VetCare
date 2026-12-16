
using VetCare.Application.DTOs.Species;

namespace VetCare.Application.Interfaces;

public interface ISpeciesService
{
    Task<IReadOnlyList<SpeciesResponseDto>> GetSpeciesAsync(
        bool includeInactive = false);

    Task<SpeciesResponseDto?> GetSpeciesByIdAsync(Guid id);

    Task<SpeciesResponseDto> CreateSpeciesAsync(
        CreateSpeciesRequestDto request);

    Task<bool> DeactivateSpeciesAsync(Guid id);

    Task<bool> ReactivateSpeciesAsync(Guid id);
}
