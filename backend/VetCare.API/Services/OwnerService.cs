
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.Owners;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class OwnerService : IOwnerService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IValidator<UpdateOwnerRequestDto> _updateValidator;

    public OwnerService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IValidator<UpdateOwnerRequestDto> updateValidator)
    {
        _context = context;
        _userManager = userManager;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<OwnerListItemDto>> GetOwnersAsync()
    {
        var owners = await _userManager.GetUsersInRoleAsync("PetOwner");

        var ownerIds = owners
            .Select(owner => owner.Id)
            .ToList();

        var petCounts = await _context.Pets
            .AsNoTracking()
            .Where(p => ownerIds.Contains(p.OwnerId) && p.IsActive)
            .GroupBy(p => p.OwnerId)
            .Select(group => new
            {
                OwnerId = group.Key,
                Count = group.Count()
            })
            .ToDictionaryAsync(x => x.OwnerId, x => x.Count);

        return owners
            .OrderBy(owner => owner.LastName)
            .ThenBy(owner => owner.FirstName)
            .Select(owner => new OwnerListItemDto
            {
                Id = owner.Id,
                FirstName = owner.FirstName,
                LastName = owner.LastName,
                Email = owner.Email ?? string.Empty,
                PhoneNumber = owner.PhoneNumber,
                IsActive = owner.IsActive,
                PetCount = petCounts.GetValueOrDefault(owner.Id)
            })
            .ToList();
    }

    public async Task<OwnerResponseDto?> GetOwnerByIdAsync(string id)
    {
        var owner = await _userManager.FindByIdAsync(id);

        if (owner is null ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            return null;
        }

        return MapToResponse(owner);
    }

    public async Task<OwnerResponseDto?> GetMyProfileAsync(string ownerId)
    {
        var owner = await _userManager.FindByIdAsync(ownerId);

        if (owner is null ||
            !owner.IsActive ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            return null;
        }

        return MapToResponse(owner);
    }

    public async Task<OwnerResponseDto?> UpdateOwnerAsync(
        string id,
        UpdateOwnerRequestDto request)
    {
        var validationResult =
            await _updateValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var owner = await _userManager.FindByIdAsync(id);

        if (owner is null ||
            !owner.IsActive ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            return null;
        }

        owner.FirstName = request.FirstName.Trim();
        owner.LastName = request.LastName.Trim();
        owner.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
            ? null
            : request.PhoneNumber.Trim();

        var result = await _userManager.UpdateAsync(owner);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        return MapToResponse(owner);
    }

    public async Task<bool> DeactivateOwnerAsync(string id)
    {
        var owner = await _userManager.FindByIdAsync(id);

        if (owner is null ||
            !owner.IsActive ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            return false;
        }

        owner.IsActive = false;

        var result = await _userManager.UpdateAsync(owner);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        return true;
    }

    private static OwnerResponseDto MapToResponse(ApplicationUser owner)
    {
        return new OwnerResponseDto
        {
            Id = owner.Id,
            FirstName = owner.FirstName,
            LastName = owner.LastName,
            Email = owner.Email ?? string.Empty,
            PhoneNumber = owner.PhoneNumber,
            IsActive = owner.IsActive,
            CreatedAt = owner.CreatedAt
        };
    }
}
