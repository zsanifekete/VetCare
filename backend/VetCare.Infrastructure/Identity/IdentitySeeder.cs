
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace VetCare.Infrastructure.Identity;

public static class IdentitySeeder
{
    private static readonly string[] Roles =
    [
        "Admin",
        "Veterinarian",
        "Assistant",
        "PetOwner"
    ];

    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role '{role}': " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var email = configuration["Admin:Email"]
            ?? throw new InvalidOperationException(
                "Admin email is not configured.");

        var password = configuration["Admin:Password"]
            ?? throw new InvalidOperationException(
                "Admin password is not configured.");

        var firstName = configuration["Admin:FirstName"] ?? "VetCare";
        var lastName = configuration["Admin:LastName"] ?? "Administrator";

        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            if (!await userManager.IsInRoleAsync(existingUser, "Admin"))
            {
                throw new InvalidOperationException(
                    "The configured Admin email already belongs to a non-Admin user.");
            }

            if (!existingUser.EmailConfirmed)
            {
                var confirmationToken = await userManager
                    .GenerateEmailConfirmationTokenAsync(existingUser);
                await userManager.ConfirmEmailAsync(existingUser, confirmationToken);
            }

            return;
        }

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(admin, password);

        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Failed to create Admin user: " +
                string.Join("; ", createResult.Errors.Select(e => e.Description)));
        }

        var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(admin);

            throw new InvalidOperationException(
                "Failed to assign Admin role: " +
                string.Join("; ", roleResult.Errors.Select(e => e.Description)));
        }
    }
}
