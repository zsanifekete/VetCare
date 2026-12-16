using VetCare.Application.DTOs.Admin;

namespace VetCare.Application.Interfaces;

public interface IServiceOfferingService
{
    Task<IReadOnlyList<ServiceOfferingDto>> GetServiceOfferingsAsync(bool includeInactive);

    Task<ServiceOfferingDto?> GetServiceOfferingByIdAsync(
        Guid id,
        bool includeInactive);

    Task<ServiceOfferingDto> CreateServiceOfferingAsync(SaveServiceOfferingRequestDto request);

    Task<ServiceOfferingDto?> UpdateServiceOfferingAsync(
        Guid id,
        SaveServiceOfferingRequestDto request);

    Task<bool> DeactivateServiceOfferingAsync(Guid id);

    Task<bool> ReactivateServiceOfferingAsync(Guid id);
}
