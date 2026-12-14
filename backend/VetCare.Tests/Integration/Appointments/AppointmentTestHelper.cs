using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using VetCare.Application.DTOs;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.Interfaces;
using VetCare.Infrastructure.Identity;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Appointments;

public static class AppointmentTestHelper
{
    public static async Task<AuthResponseDto> RegisterVeterinarianAsync(
        WebApplicationFactory<Program> factory,
        string email = "appointment-veterinarian@example.com")
    {
        using var scope = factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "John",
            LastName = "Veterinarian",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(
            user,
            "Password123!");

        Assert.True(
            createResult.Succeeded,
            string.Join("; ", createResult.Errors.Select(
                error => error.Description)));

        var roleResult = await userManager.AddToRoleAsync(
            user,
            "Veterinarian");

        Assert.True(
            roleResult.Succeeded,
            string.Join("; ", roleResult.Errors.Select(
                error => error.Description)));

        var jwtTokenService = scope.ServiceProvider
            .GetRequiredService<IJwtTokenService>();

        var tokenUser = new TokenUserDto
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName
        };

        var (token, expiresAt) = jwtTokenService.GenerateToken(
            tokenUser,
            new[] { "Veterinarian" });

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = new[] { "Veterinarian" }
        };
    }

    public static async Task<AuthResponseDto> RegisterAssistantAsync(
        HttpClient client,
        string email = "appointment-assistant@example.com")
    {
        var request = new RegisterRequestDto
        {
            FirstName = "Jane",
            LastName = "Assistant",
            Email = email,
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "Assistant"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(
            System.Net.HttpStatusCode.OK,
            response.StatusCode);

        var auth = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(auth);

        return auth;
    }

    public static void SetBearerToken(
        HttpClient client,
        string token)
    {
        OwnerTestHelper.SetBearerToken(client, token);
    }
}