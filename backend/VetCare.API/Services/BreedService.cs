
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.Species;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class BreedService : IBreedService
{
    private readonly ApplicationDbContext _context;
    private readonly IValidator<CreateBreedRequestDto> _createValidator;

    public BreedService(
        ApplicationDbContext context,
        IValidator<CreateBreedRequestDto> createValidator)
    {
        _context = context;
        _createValidator = createValidator;
    }

    public async Task<IReadOnlyList<BreedResponseDto>> GetBreedsAsync(
        Guid? speciesId,
        bool includeInactive = false)
    {
        var query = _context.Breeds.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(breed => breed.IsActive);
        }

        if (speciesId.HasValue)
        {
            query = query.Where(breed =>
                breed.SpeciesId == speciesId.Value);
        }

        return await query
            .OrderBy(breed => breed.Name)
            .Select(breed => new BreedResponseDto
            {
                Id = breed.Id,
                SpeciesId = breed.SpeciesId,
                Name = breed.Name,
                IsActive = breed.IsActive
            })
            .ToListAsync();
    }

    public async Task<BreedResponseDto?> GetBreedByIdAsync(Guid id)
    {
        var breed = await _context.Breeds
            .AsNoTracking()
            .FirstOrDefaultAsync(breed =>
                breed.Id == id && breed.IsActive);

        return breed is null ? null : MapToResponse(breed);
    }

    public async Task<BreedResponseDto> CreateBreedAsync(
        CreateBreedRequestDto request)
    {
        var validationResult =
            await _createValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join(" ", validationResult.Errors.Select(error => error.ErrorMessage)));
        }

        var species = await _context.Species
            .FirstOrDefaultAsync(species =>
                species.Id == request.SpeciesId && species.IsActive);

        if (species is null)
        {
            throw new ApplicationValidationException(
                "The specified species does not exist or is inactive.");
        }

        var name = request.Name.Trim();

        var alreadyExists = await _context.Breeds
            .AnyAsync(breed =>
                breed.SpeciesId == request.SpeciesId &&
                breed.Name.ToLower() == name.ToLower());

        if (alreadyExists)
        {
            throw new ConflictException(
                "A breed with this name already exists for the selected species.");
        }

        var breed = new Breed
        {
            SpeciesId = request.SpeciesId,
            Name = name
        };

        _context.Breeds.Add(breed);
        await _context.SaveChangesAsync();

        return MapToResponse(breed);
    }

    public async Task<bool> DeactivateBreedAsync(Guid id)
    {
        var breed = await _context.Breeds
            .FirstOrDefaultAsync(breed =>
                breed.Id == id && breed.IsActive);

        if (breed is null)
        {
            return false;
        }

        breed.IsActive = false;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ReactivateBreedAsync(Guid id)
    {
        var breed = await _context.Breeds
            .FirstOrDefaultAsync(item => item.Id == id && !item.IsActive);
        if (breed is null)
        {
            return false;
        }

        var speciesIsActive = await _context.Species.AnyAsync(species =>
            species.Id == breed.SpeciesId && species.IsActive);
        if (!speciesIsActive)
        {
            throw new ConflictException(
                "The breed cannot be reactivated while its species is inactive.");
        }

        breed.IsActive = true;
        await _context.SaveChangesAsync();
        return true;
    }

    private static BreedResponseDto MapToResponse(Breed breed)
    {
        return new BreedResponseDto
        {
            Id = breed.Id,
            SpeciesId = breed.SpeciesId,
            Name = breed.Name,
            IsActive = breed.IsActive
        };
    }
}
