
using VetCare.Application.DTOs.Vaccinations;

namespace VetCare.Application.Interfaces;

public interface IVaccinationService
{
    Task<VaccinationResponseDto> CreateVaccinationAsync(
        CreateVaccinationRequestDto request,
        string veterinarianId);

    Task<IReadOnlyList<VaccinationResponseDto>> GetVaccinationsAsync(
        Guid? petId,
        string? ownerId);

    Task<VaccinationResponseDto?> GetVaccinationByIdAsync(
        Guid id,
        string? ownerId);

    Task<VaccinationResponseDto?> UpdateVaccinationAsync(
        Guid id,
        UpdateVaccinationRequestDto request);
}
