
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
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;

    public OwnerService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IValidator<UpdateOwnerRequestDto> updateValidator,
        IEmailSender emailSender,
        IConfiguration configuration)
    {
        _context = context;
        _userManager = userManager;
        _updateValidator = updateValidator;
        _emailSender = emailSender;
        _configuration = configuration;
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
                EmailConfirmed = owner.EmailConfirmed,
                PetCount = petCounts.GetValueOrDefault(owner.Id)
            })
            .ToList();
    }

    public async Task<OwnerResponseDto> InviteOwnerAsync(
        InviteOwnerRequestDto request)
    {
        var email = request.Email.Trim();
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
        {
            throw new ApplicationValidationException(
                "A first name, last name and valid email address are required.");
        }

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException(
                "A user with this email address already exists.");
        }

        var owner = new ApplicationUser
        {
            UserName = email,
            Email = email,
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            IsActive = true,
            EmailConfirmed = false,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _userManager.CreateAsync(owner);
        if (!created.Succeeded)
        {
            throw new ApplicationValidationException(
                string.Join(" ", created.Errors.Select(error => error.Description)));
        }

        var roleResult = await _userManager.AddToRoleAsync(owner, "PetOwner");
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(owner);
            throw new InvalidOperationException(
                string.Join(" ", roleResult.Errors.Select(error => error.Description)));
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(owner);
        var baseUrl = _configuration["Frontend:BaseUrl"]?.TrimEnd('/')
            ?? "http://localhost:5173";
        var actionUrl = $"{baseUrl}/fiok-aktivalas?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";

        try
        {
            await _emailSender.SendAccountLinkAsync(
                email,
                "VetCare-gazdifiók meghívó",
                $"Szia {owner.FirstName}! A rendelő létrehozta a VetCare-fiókodat. A meghívó elfogadásával állítsd be a jelszavad:",
                actionUrl);
        }
        catch
        {
            await _userManager.DeleteAsync(owner);
            throw;
        }

        return MapToResponse(owner);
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
            await _userManager.IsInRoleAsync(owner, "Admin") ||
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
            await _userManager.IsInRoleAsync(owner, "Admin") ||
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
            await _userManager.IsInRoleAsync(owner, "Admin") ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            return false;
        }

        owner.IsActive = false;

        await UpdateSecurityStampAsync(owner);
        var result = await _userManager.UpdateAsync(owner);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        return true;
    }

    public async Task<bool> ReactivateOwnerAsync(string id)
    {
        var owner = await _userManager.FindByIdAsync(id);

        if (owner is null ||
            owner.IsActive ||
            await _userManager.IsInRoleAsync(owner, "Admin") ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            return false;
        }

        owner.IsActive = true;
        await UpdateSecurityStampAsync(owner);
        var result = await _userManager.UpdateAsync(owner);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        return true;
    }

    public async Task<bool> DeleteDeactivatedOwnerAsync(string id)
    {
        var owner = await _userManager.FindByIdAsync(id);
        if (owner is null)
        {
            return false;
        }

        if (owner.IsActive)
        {
            throw new ConflictException("A fiók végleges törlése előtt deaktiváld a gazdit.");
        }

        if (await _userManager.IsInRoleAsync(owner, "Admin") ||
            !await _userManager.IsInRoleAsync(owner, "PetOwner"))
        {
            return false;
        }

        var hasPets = await _context.Pets.AnyAsync(pet => pet.OwnerId == id);
        if (hasPets)
        {
            throw new ConflictException("Ehhez a gazdihoz kisállat-adatlap vagy előzmény kapcsolódik. A nyilvántartás megőrzése érdekében a fiók nem törölhető; maradjon deaktiválva.");
        }

        var result = await _userManager.DeleteAsync(owner);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join(" ", result.Errors.Select(error => error.Description)));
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
            EmailConfirmed = owner.EmailConfirmed,
            CreatedAt = owner.CreatedAt
        };
    }

    private async Task UpdateSecurityStampAsync(ApplicationUser owner)
    {
        var result = await _userManager.UpdateSecurityStampAsync(owner);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(error => error.Description)));
        }
    }
}
