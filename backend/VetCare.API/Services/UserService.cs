
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VetCare.Application.Exceptions;
using VetCare.Application.DTOs.Users;
using VetCare.Application.Interfaces;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext? _context;

    public UserService(UserManager<ApplicationUser> userManager)
        : this(
            userManager,
            new NoopEmailSender(),
            new ConfigurationBuilder().Build())
    {
    }

    public UserService(
        UserManager<ApplicationUser> userManager,
        IEmailSender emailSender,
        IConfiguration configuration)
        : this(userManager, emailSender, configuration, null)
    {
    }

    public UserService(
        UserManager<ApplicationUser> userManager,
        IEmailSender emailSender,
        IConfiguration configuration,
        ApplicationDbContext? context)
    {
        _userManager = userManager;
        _emailSender = emailSender;
        _configuration = configuration;
        _context = context;
    }

    public async Task<UserProfileDto?> GetCurrentUserProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new UserProfileDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            Roles = roles,
            IsActive = user.IsActive,
            EmailConfirmed = user.EmailConfirmed,
            CreatedAt = user.CreatedAt
        };
    }

    private async Task UpdateSecurityStampAsync(ApplicationUser user)
    {
        var result = await _userManager.UpdateSecurityStampAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(error => error.Description)));
        }
    }

    public async Task<IReadOnlyList<StaffDirectoryItemDto>> GetVeterinariansAsync()
    {
        var users = await _userManager.GetUsersInRoleAsync("Veterinarian");
        return users
            .Where(user => user.IsActive)
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .Select(user => new StaffDirectoryItemDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName
            })
            .ToList();
    }

    public async Task<IReadOnlyList<UserProfileDto>> GetStaffAsync()
    {
        var users = (await _userManager.GetUsersInRoleAsync("Admin"))
            .Concat(await _userManager.GetUsersInRoleAsync("Assistant"))
            .Concat(await _userManager.GetUsersInRoleAsync("Veterinarian"))
            .DistinctBy(user => user.Id)
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .ToList();

        var result = new List<UserProfileDto>(users.Count);
        foreach (var user in users)
        {
            result.Add(new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                Roles = await _userManager.GetRolesAsync(user),
                IsActive = user.IsActive,
                EmailConfirmed = user.EmailConfirmed,
                CreatedAt = user.CreatedAt
            });
        }

        return result;
    }

    public async Task<StaffInvitationResponseDto> InviteStaffAsync(
        CreateStaffInvitationRequestDto request)
    {
        var email = request.Email.Trim();
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
        {
            throw new VetCare.Application.Exceptions.ApplicationValidationException(
                "A first name, last name and valid email address are required.");
        }

        if (request.Role is not ("Assistant" or "Veterinarian"))
        {
            throw new Application.Exceptions.ApplicationValidationException(
                "Only Assistant and Veterinarian accounts can be invited here.");
        }

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            throw new Application.Exceptions.ConflictException(
                "A user with this email address already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            EmailConfirmed = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _userManager.CreateAsync(user);
        if (!created.Succeeded)
        {
            throw new Application.Exceptions.ApplicationValidationException(
                string.Join(" ", created.Errors.Select(error => error.Description)));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, request.Role);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            throw new InvalidOperationException(
                string.Join(" ", roleResult.Errors.Select(error => error.Description)));
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        string? invitationUrl;
        try
        {
            invitationUrl = await SendStaffInvitationAsync(user, email, token);
        }
        catch
        {
            await _userManager.DeleteAsync(user);
            throw;
        }

        return new StaffInvitationResponseDto
        {
            Staff = new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = email,
                Roles = [request.Role],
                IsActive = user.IsActive,
                EmailConfirmed = user.EmailConfirmed,
                CreatedAt = user.CreatedAt
            },
            InvitationUrl = invitationUrl
        };
    }

    private Task<string?> SendStaffInvitationAsync(
        ApplicationUser user,
        string email,
        string token)
    {
        var actionUrl = GetInvitationUrl(email, token);

        return _emailSender.SendAccountLinkAsync(
            email,
            "VetCare dolgozói meghívó",
            $"Szia {user.FirstName}! Az adminisztrátor VetCare-fiókot hozott létre neked. A meghívó elfogadásával állítsd be a jelszavad:",
            actionUrl);
    }

    private string GetInvitationUrl(
        string email,
        string token)
    {
        var baseUrl = _configuration["Frontend:BaseUrl"]?.TrimEnd('/')
            ?? "http://localhost:5173";
        return $"{baseUrl}/fiok-aktivalas?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
    }

    private async Task<UserProfileDto> MapToProfileAsync(ApplicationUser user)
    {
        return new UserProfileDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            Roles = await _userManager.GetRolesAsync(user),
            IsActive = user.IsActive,
            EmailConfirmed = user.EmailConfirmed,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<bool> DeactivateStaffAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || !user.IsActive)
        {
            return false;
        }

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains("Admin") ||
            !roles.Any(role => role is "Assistant" or "Veterinarian"))
        {
            return false;
        }

        await UpdateSecurityStampAsync(user);
        user.IsActive = false;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        return true;
    }

    public async Task<bool> DeleteDeactivatedStaffAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return false;
        }

        if (user.IsActive)
        {
            throw new ConflictException("A fiók végleges törlése előtt deaktiváld a felhasználót.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains("Admin") ||
            !roles.Any(role => role is "Assistant" or "Veterinarian"))
        {
            return false;
        }

        if (_context is null)
        {
            throw new InvalidOperationException("A felhasználó törlésének ellenőrzéséhez adatbázis-kapcsolat szükséges.");
        }

        var hasLinkedRecords = await _context.Pets.AnyAsync(pet => pet.OwnerId == userId)
            || await _context.Appointments.AnyAsync(item => item.VeterinarianId == userId)
            || await _context.Examinations.AnyAsync(item => item.VeterinarianId == userId)
            || await _context.Vaccinations.AnyAsync(item => item.VeterinarianId == userId)
            || await _context.MedicalRecords.AnyAsync(item => item.CreatedByUserId == userId);

        if (hasLinkedRecords)
        {
            throw new ConflictException("Ehhez a felhasználóhoz kisállat-adatlap, időpont vagy egészségügyi dokumentáció kapcsolódik. A nyilvántartás megőrzése érdekében a fiók nem törölhető; maradjon deaktiválva.");
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new ConflictException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        return true;
    }

    public async Task<bool> ReactivateStaffAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || user.IsActive)
        {
            return false;
        }

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains("Admin") ||
            !roles.Any(role => role is "Assistant" or "Veterinarian"))
        {
            return false;
        }

        await UpdateSecurityStampAsync(user);
        user.IsActive = true;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        return true;
    }

    public async Task<bool> UpdateStaffRoleAsync(string userId, string role)
    {
        if (role is not ("Assistant" or "Veterinarian"))
        {
            throw new ApplicationValidationException(
                "Only Assistant and Veterinarian roles can be assigned to staff accounts.");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return false;
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Contains("Admin"))
        {
            return false;
        }
        if (currentRoles.Any(currentRole =>
            currentRole is not ("Assistant" or "Veterinarian")))
        {
            return false;
        }

        var staffRoles = currentRoles
            .Where(currentRole => currentRole is "Assistant" or "Veterinarian")
            .ToArray();
        if (staffRoles.Length == 0)
        {
            return false;
        }

        if (staffRoles.Length == 1 && staffRoles[0] == role)
        {
            return true;
        }

        var removeResult = await _userManager.RemoveFromRolesAsync(user, staffRoles);
        if (!removeResult.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", removeResult.Errors.Select(error => error.Description)));
        }

        var addResult = await _userManager.AddToRoleAsync(user, role);
        if (!addResult.Succeeded)
        {
            var rollback = await _userManager.AddToRolesAsync(user, staffRoles);
            if (!rollback.Succeeded)
            {
                throw new InvalidOperationException(
                    "The role update failed and the previous roles could not be restored: " +
                    string.Join(" ", rollback.Errors.Select(error => error.Description)));
            }

            throw new InvalidOperationException(
                string.Join(" ", addResult.Errors.Select(error => error.Description)));
        }

        await UpdateSecurityStampAsync(user);
        return true;
    }

    public async Task<StaffInvitationResponseDto?> ResendStaffInvitationAsync(
        string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || !user.IsActive || user.EmailConfirmed)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains("Admin") ||
            !roles.Any(role => role is "Assistant" or "Veterinarian"))
        {
            return null;
        }

        var email = user.Email
            ?? throw new InvalidOperationException("The staff account has no email address.");
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var invitationUrl = await SendStaffInvitationAsync(user, email, token);

        return new StaffInvitationResponseDto
        {
            Staff = await MapToProfileAsync(user),
            InvitationUrl = invitationUrl
        };
    }

    private sealed class NoopEmailSender : IEmailSender
    {
        public Task<string?> SendAccountLinkAsync(
            string email,
            string subject,
            string introduction,
            string actionUrl) => Task.FromResult<string?>(null);
    }
}
