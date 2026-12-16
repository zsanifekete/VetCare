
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

        if (owner is null ||
            !owner.IsActive ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            throw new ApplicationValidationException(
                "The specified owner is invalid.");
        }

        var species = await GetActiveSpeciesAsync(request.SpeciesId);

        var breed = await GetValidBreedAsync(
            request.BreedId,
            request.SpeciesId);

        await EnsureMicrochipIsUniqueAsync(
            request.MicrochipNumber,
            null);

        var pet = new Pet
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            SpeciesId = species.Id,
            BreedId = breed?.Id,
            Gender = request.Gender,
            DateOfBirth = request.DateOfBirth,
            Weight = request.Weight,
            Color = request.Color,
            MicrochipNumber = NormalizeMicrochip(request.MicrochipNumber)
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        return (await GetPetByIdAsync(pet.Id, null))!;
    }

    public async Task<IReadOnlyList<PetResponseDto>> GetPetsAsync(
        string? ownerId,
        bool includeInactive = false)
    {
        var query = _context.Pets
            .AsNoTracking()
            .Where(p => includeInactive || p.IsActive);

        if (ownerId is not null)
        {
            query = query.Where(p => p.OwnerId == ownerId);
        }

        return await BuildResponseQuery(query)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<PetResponseDto?> GetPetByIdAsync(
        Guid id,
        string? ownerId,
        bool includeInactive = false)
    {
        var query = _context.Pets
            .AsNoTracking()
            .Where(p => p.Id == id && (includeInactive || p.IsActive));

        if (ownerId is not null)
        {
            query = query.Where(p => p.OwnerId == ownerId);
        }

        return await BuildResponseQuery(query)
            .FirstOrDefaultAsync();
    }

    public async Task<PetResponseDto?> UpdatePetAsync(
        Guid id,
        UpdatePetRequestDto request,
        string? ownerId,
        bool includeInactive = false)
    {
        var validationResult =
            await _updateValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var query = _context.Pets
            .Where(p => p.Id == id && (includeInactive || p.IsActive));

        if (ownerId is not null)
        {
            query = query.Where(p => p.OwnerId == ownerId);
        }

        var pet = await query.FirstOrDefaultAsync();

        if (pet is null)
        {
            return null;
        }

        var species = await GetActiveSpeciesAsync(request.SpeciesId);

        var breed = await GetValidBreedAsync(
            request.BreedId,
            request.SpeciesId);

        await EnsureMicrochipIsUniqueAsync(
            request.MicrochipNumber,
            id);

        pet.Name = request.Name.Trim();
        pet.SpeciesId = species.Id;
        pet.BreedId = breed?.Id;
        pet.Gender = request.Gender;
        pet.DateOfBirth = request.DateOfBirth;
        pet.Weight = request.Weight;
        pet.Color = request.Color;
        pet.MicrochipNumber = NormalizeMicrochip(request.MicrochipNumber);
        pet.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetPetByIdAsync(pet.Id, null, includeInactive);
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

    public async Task<bool> ReactivatePetAsync(Guid id)
    {
        var pet = await _context.Pets
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsActive);

        if (pet is null)
        {
            return false;
        }

        pet.IsActive = true;
        pet.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    private async Task<Species> GetActiveSpeciesAsync(Guid speciesId)
    {
        var species = await _context.Species
            .FirstOrDefaultAsync(s =>
                s.Id == speciesId && s.IsActive);

        if (species is null)
        {
            throw new ApplicationValidationException(
                "The specified species does not exist or is inactive.");
        }

        return species;
    }

    private async Task<Breed?> GetValidBreedAsync(
        Guid? breedId,
        Guid speciesId)
    {
        if (!breedId.HasValue)
        {
            return null;
        }

        var breed = await _context.Breeds
            .FirstOrDefaultAsync(b =>
                b.Id == breedId.Value &&
                b.SpeciesId == speciesId &&
                b.IsActive);

        if (breed is null)
        {
            throw new ApplicationValidationException(
                "The specified breed is invalid, inactive, or does not belong to the selected species.");
        }

        return breed;
    }

    private async Task EnsureMicrochipIsUniqueAsync(
        string? microchipNumber,
        Guid? excludedPetId)
    {
        var normalizedMicrochip = NormalizeMicrochip(microchipNumber);

        if (normalizedMicrochip is null)
        {
            return;
        }

        var query = _context.Pets
            .Where(p => p.MicrochipNumber == normalizedMicrochip);

        if (excludedPetId.HasValue)
        {
            query = query.Where(p => p.Id != excludedPetId.Value);
        }

        if (await query.AnyAsync())
        {
            throw new ConflictException(
                "This microchip number is already registered.");
        }
    }

    private IQueryable<PetResponseDto> BuildResponseQuery(
        IQueryable<Pet> pets)
    {
        return
            from pet in pets
            join species in _context.Species
                on pet.SpeciesId equals species.Id
            join breed in _context.Breeds
                on pet.BreedId equals (Guid?)breed.Id into breedGroup
            from breed in breedGroup.DefaultIfEmpty()
            select new PetResponseDto
            {
                Id = pet.Id,
                OwnerId = pet.OwnerId,
                Name = pet.Name,
                SpeciesId = species.Id,
                SpeciesName = species.Name,
                BreedId = breed == null ? null : breed.Id,
                BreedName = breed == null ? null : breed.Name,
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

    private static string? NormalizeMicrochip(string? microchipNumber)
    {
        return string.IsNullOrWhiteSpace(microchipNumber)
            ? null
            : microchipNumber.Trim();
    }
}
