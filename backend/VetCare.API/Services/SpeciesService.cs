
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.Species;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class SpeciesService : ISpeciesService
{
    private readonly ApplicationDbContext _context;
    private readonly IValidator<CreateSpeciesRequestDto> _createValidator;

    public SpeciesService(
        ApplicationDbContext context,
        IValidator<CreateSpeciesRequestDto> createValidator)
    {
        _context = context;
        _createValidator = createValidator;
    }

    public async Task<IReadOnlyList<SpeciesResponseDto>> GetSpeciesAsync()
    {
        return await _context.Species
            .AsNoTracking()
            .Where(species => species.IsActive)
            .OrderBy(species => species.Name)
            .Select(species => new SpeciesResponseDto
            {
                Id = species.Id,
                Name = species.Name,
                IsActive = species.IsActive
            })
            .ToListAsync();
    }

    public async Task<SpeciesResponseDto?> GetSpeciesByIdAsync(Guid id)
    {
        var species = await _context.Species
            .AsNoTracking()
            .FirstOrDefaultAsync(species =>
                species.Id == id && species.IsActive);

        return species is null ? null : MapToResponse(species);
    }

    public async Task<SpeciesResponseDto> CreateSpeciesAsync(
        CreateSpeciesRequestDto request)
    {
        var validationResult =
            await _createValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join(" ", validationResult.Errors.Select(error => error.ErrorMessage)));
        }

        var name = request.Name.Trim();

        var alreadyExists = await _context.Species
            .AnyAsync(species => species.Name.ToLower() == name.ToLower());

        if (alreadyExists)
        {
            throw new ConflictException(
                "A species with this name already exists.");
        }

        var species = new Species
        {
            Name = name
        };

        _context.Species.Add(species);
        await _context.SaveChangesAsync();

        return MapToResponse(species);
    }

    public async Task<bool> DeactivateSpeciesAsync(Guid id)
    {
        var species = await _context.Species
            .FirstOrDefaultAsync(species =>
                species.Id == id && species.IsActive);

        if (species is null)
        {
            return false;
        }

        var hasActiveBreeds = await _context.Breeds
            .AnyAsync(breed =>
                breed.SpeciesId == id && breed.IsActive);

        if (hasActiveBreeds)
        {
            throw new ConflictException(
                "The species cannot be deactivated while it has active breeds.");
        }

        species.IsActive = false;

        await _context.SaveChangesAsync();

        return true;
    }

    private static SpeciesResponseDto MapToResponse(Species species)
    {
        return new SpeciesResponseDto
        {
            Id = species.Id,
            Name = species.Name,
            IsActive = species.IsActive
        };
    }
}
