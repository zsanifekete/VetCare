
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.Pets;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class PetService : IPetService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IValidator<CreatePetRequestDto> _createValidator;
    private readonly IValidator<UpdatePetRequestDto> _updateValidator;

    public PetService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IValidator<CreatePetRequestDto> createValidator,
        IValidator<UpdatePetRequestDto> updateValidator)
    {
        _context = context;
        _userManager = userManager;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<PetResponseDto> CreatePetAsync(
        CreatePetRequestDto request,
        string ownerId)
    {
        var validationResult =
            await _createValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var owner = await _userManager.FindByIdAsync(ownerId);

        if (owner is null || !owner.IsActive ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            throw new ApplicationValidationException(
                "The specified owner is invalid.");
        }

        if (!string.IsNullOrWhiteSpace(request.MicrochipNumber))
        {
            var microchipExists = await _context.Pets
                .AnyAsync(p => p.MicrochipNumber == request.MicrochipNumber);

            if (microchipExists)
            {
                throw new ConflictException(
                    "This microchip number is already registered.");
            }
        }

        var pet = new Pet
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            Species = request.Species,
            Breed = request.Breed,
            Gender = request.Gender,
            DateOfBirth = request.DateOfBirth,
            Weight = request.Weight,
            Color = request.Color,
            MicrochipNumber = request.MicrochipNumber
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        return MapToResponse(pet);
    }

    public async Task<IReadOnlyList<PetResponseDto>> GetPetsAsync(
        string? ownerId)
    {
        var query = _context.Pets
            .AsNoTracking()
            .Where(p => p.IsActive);

        if (ownerId is not null)
        {
            query = query.Where(p => p.OwnerId == ownerId);
        }

        var pets = await query
            .OrderBy(p => p.Name)
            .ToListAsync();

        return pets.Select(MapToResponse).ToList();
    }

    public async Task<PetResponseDto?> GetPetByIdAsync(
        Guid id,
        string? ownerId)
    {
        var query = _context.Pets
            .AsNoTracking()
            .Where(p => p.Id == id && p.IsActive);

        if (ownerId is not null)
        {
            query = query.Where(p => p.OwnerId == ownerId);
        }

        var pet = await query.FirstOrDefaultAsync();

        return pet is null ? null : MapToResponse(pet);
    }

    public async Task<PetResponseDto?> UpdatePetAsync(
        Guid id,
        UpdatePetRequestDto request,
        string? ownerId)
    {
        var validationResult =
            await _updateValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var query = _context.Pets
            .Where(p => p.Id == id && p.IsActive);

        if (ownerId is not null)
        {
            query = query.Where(p => p.OwnerId == ownerId);
        }

        var pet = await query.FirstOrDefaultAsync();

        if (pet is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(request.MicrochipNumber))
        {
            var microchipExists = await _context.Pets
                .AnyAsync(p =>
                    p.Id != id &&
                    p.MicrochipNumber == request.MicrochipNumber);

            if (microchipExists)
            {
                throw new ConflictException(
                    "This microchip number is already registered.");
            }
        }

        pet.Name = request.Name.Trim();
        pet.Species = request.Species;
        pet.Breed = request.Breed;
        pet.Gender = request.Gender;
        pet.DateOfBirth = request.DateOfBirth;
        pet.Weight = request.Weight;
        pet.Color = request.Color;
        pet.MicrochipNumber = request.MicrochipNumber;
        pet.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(pet);
    }

    public async Task<bool> DeactivatePetAsync(
        Guid id,
        string? ownerId)
    {
        var query = _context.Pets
            .Where(p => p.Id == id && p.IsActive);

        if (ownerId is not null)
        {
            query = query.Where(p => p.OwnerId == ownerId);
        }

        var pet = await query.FirstOrDefaultAsync();

        if (pet is null)
        {
            return false;
        }

        pet.IsActive = false;
        pet.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private static PetResponseDto MapToResponse(Pet pet)
    {
        return new PetResponseDto
        {
            Id = pet.Id,
            OwnerId = pet.OwnerId,
            Name = pet.Name,
            Species = pet.Species,
            Breed = pet.Breed,
            Gender = pet.Gender,
            DateOfBirth = pet.DateOfBirth,
            Weight = pet.Weight,
            Color = pet.Color,
            MicrochipNumber = pet.MicrochipNumber,
            IsActive = pet.IsActive,
            CreatedAt = pet.CreatedAt,
            UpdatedAt = pet.UpdatedAt
        };
    }
}
