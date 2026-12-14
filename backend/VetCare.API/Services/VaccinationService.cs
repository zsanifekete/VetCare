
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.Vaccinations;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class VaccinationService : IVaccinationService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public VaccinationService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<VaccinationResponseDto> CreateVaccinationAsync(
        CreateVaccinationRequestDto request,
        string veterinarianId)
    {
        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == request.PetId && p.IsActive);

        if (pet is null)
        {
            throw new KeyNotFoundException(
                "The pet does not exist or is inactive.");
        }

        var user = await _userManager.FindByIdAsync(veterinarianId);

        if (user is null || !user.IsActive)
        {
            throw new KeyNotFoundException(
                "The user does not exist or is inactive.");
        }

        var isVeterinarian = await _userManager.IsInRoleAsync(
            user,
            "Veterinarian");

        var isAdmin = await _userManager.IsInRoleAsync(
            user,
            "Admin");

        if (!isVeterinarian && !isAdmin)
        {
            throw new ForbiddenException(
                "Only administrators and veterinarians can record vaccinations.");
        }

        var vaccination = new Vaccination
        {
            PetId = request.PetId,
            VaccineName = request.VaccineName.Trim(),
            VaccinationType = request.VaccinationType,
            AdministeredAt = request.AdministeredAt,
            NextDueDate = request.NextDueDate,
            VeterinarianId = veterinarianId,
            Notes = request.Notes?.Trim()
        };

        _context.Vaccinations.Add(vaccination);

        await _context.SaveChangesAsync();

        return MapToResponse(vaccination);
    }

    public async Task<IReadOnlyList<VaccinationResponseDto>>
        GetVaccinationsAsync(Guid? petId, string? ownerId)
    {
        var query = _context.Vaccinations
            .AsNoTracking()
            .AsQueryable();

        if (petId.HasValue)
        {
            query = query.Where(
                vaccination => vaccination.PetId == petId.Value);
        }

        if (ownerId is not null)
        {
            query = query.Where(vaccination =>
                _context.Pets.Any(pet =>
                    pet.Id == vaccination.PetId &&
                    pet.OwnerId == ownerId));
        }

        var vaccinations = await query
            .OrderByDescending(vaccination => vaccination.AdministeredAt)
            .ToListAsync();

        return vaccinations
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<VaccinationResponseDto?> GetVaccinationByIdAsync(
        Guid id,
        string? ownerId)
    {
        var vaccination = await _context.Vaccinations
            .AsNoTracking()
            .FirstOrDefaultAsync(vaccination => vaccination.Id == id);

        if (vaccination is null)
        {
            return null;
        }

        if (ownerId is not null)
        {
            var hasAccess = await _context.Pets.AnyAsync(pet =>
                pet.Id == vaccination.PetId &&
                pet.OwnerId == ownerId);

            if (!hasAccess)
            {
                throw new ForbiddenException(
                    "You are not allowed to access this vaccination.");
            }
        }

        return MapToResponse(vaccination);
    }

    public async Task<VaccinationResponseDto?> UpdateVaccinationAsync(
        Guid id,
        UpdateVaccinationRequestDto request)
    {
        var vaccination = await _context.Vaccinations
            .FirstOrDefaultAsync(vaccination => vaccination.Id == id);

        if (vaccination is null)
        {
            return null;
        }

        vaccination.VaccineName = request.VaccineName.Trim();
        vaccination.VaccinationType = request.VaccinationType;
        vaccination.AdministeredAt = request.AdministeredAt;
        vaccination.NextDueDate = request.NextDueDate;
        vaccination.Notes = request.Notes?.Trim();
        vaccination.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(vaccination);
    }

    private static VaccinationResponseDto MapToResponse(
        Vaccination vaccination)
    {
        return new VaccinationResponseDto
        {
            Id = vaccination.Id,
            PetId = vaccination.PetId,
            VaccineName = vaccination.VaccineName,
            VaccinationType = vaccination.VaccinationType,
            AdministeredAt = vaccination.AdministeredAt,
            NextDueDate = vaccination.NextDueDate,
            VeterinarianId = vaccination.VeterinarianId,
            Notes = vaccination.Notes,
            CreatedAt = vaccination.CreatedAt,
            UpdatedAt = vaccination.UpdatedAt
        };
    }
}
