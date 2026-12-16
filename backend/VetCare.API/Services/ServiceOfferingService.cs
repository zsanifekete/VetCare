using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.Admin;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class ServiceOfferingService : IServiceOfferingService
{
    private readonly ApplicationDbContext _context;

    public ServiceOfferingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ServiceOfferingDto>> GetServiceOfferingsAsync(
        bool includeInactive)
    {
        var query = _context.ServiceOfferings.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(service => service.IsActive);
        }

        return await query
            .OrderBy(service => service.Name)
            .Select(service => MapToDto(service))
            .ToListAsync();
    }

    public async Task<ServiceOfferingDto?> GetServiceOfferingByIdAsync(
        Guid id,
        bool includeInactive)
    {
        var service = await _context.ServiceOfferings
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.Id == id && (includeInactive || item.IsActive));
        return service is null ? null : MapToDto(service);
    }

    public async Task<ServiceOfferingDto> CreateServiceOfferingAsync(
        SaveServiceOfferingRequestDto request)
    {
        ValidateRequest(request);
        var name = request.Name.Trim();
        if (await _context.ServiceOfferings.AnyAsync(service =>
            service.Name.ToLower() == name.ToLower()))
        {
            throw new ConflictException(
                "A service with this name already exists.");
        }

        var service = new ServiceOffering
        {
            Name = name,
            Description = request.Description.Trim(),
            DurationMinutes = request.DurationMinutes,
            Price = request.Price
        };
        _context.ServiceOfferings.Add(service);
        await _context.SaveChangesAsync();
        return MapToDto(service);
    }

    public async Task<ServiceOfferingDto?> UpdateServiceOfferingAsync(
        Guid id,
        SaveServiceOfferingRequestDto request)
    {
        ValidateRequest(request);
        var service = await _context.ServiceOfferings
            .FirstOrDefaultAsync(item => item.Id == id);
        if (service is null)
        {
            return null;
        }

        var name = request.Name.Trim();
        if (await _context.ServiceOfferings.AnyAsync(item =>
            item.Id != id &&
            item.Name.ToLower() == name.ToLower()))
        {
            throw new ConflictException(
                "A service with this name already exists.");
        }

        service.Name = name;
        service.Description = request.Description.Trim();
        service.DurationMinutes = request.DurationMinutes;
        service.Price = request.Price;
        service.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return MapToDto(service);
    }

    public async Task<bool> DeactivateServiceOfferingAsync(Guid id)
    {
        var service = await _context.ServiceOfferings
            .FirstOrDefaultAsync(item => item.Id == id && item.IsActive);
        if (service is null)
        {
            return false;
        }

        service.IsActive = false;
        service.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReactivateServiceOfferingAsync(Guid id)
    {
        var service = await _context.ServiceOfferings
            .FirstOrDefaultAsync(item => item.Id == id && !item.IsActive);
        if (service is null)
        {
            return false;
        }

        service.IsActive = true;
        service.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    private static void ValidateRequest(SaveServiceOfferingRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            request.Name.Trim().Length > 120 ||
            request.Description is null ||
            request.Description.Trim().Length > 1000 ||
            request.DurationMinutes is < 1 or > 1440 ||
            request.Price is < 0 or > 99999999.99m)
        {
            throw new ApplicationValidationException(
                "A service requires a name, a description of at most 1,000 characters, a duration from 1 to 1,440 minutes and a non-negative price.");
        }
    }

    private static ServiceOfferingDto MapToDto(ServiceOffering service)
    {
        return new ServiceOfferingDto
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price,
            IsActive = service.IsActive,
            CreatedAt = service.CreatedAt,
            UpdatedAt = service.UpdatedAt
        };
    }
}
