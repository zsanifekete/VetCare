using System.Net.Http.Headers;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;

namespace VetCare.Tests.Integration.Owners;

public static class OwnerTestHelper
{
    public static async Task<AuthResponseDto> RegisterOwnerAsync(
        HttpClient client,
        string email)
    {
        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = email,
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "PetOwner"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        response.EnsureSuccessStatusCode();

        var authResponse = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(authResponse);

        return authResponse;
    }

    public static void SetBearerToken(
        HttpClient client,
        string token)
    {
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }
}