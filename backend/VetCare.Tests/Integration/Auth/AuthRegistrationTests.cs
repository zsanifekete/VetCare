
using System.Net;
using VetCare.Application.DTOs.Authentication;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Auth;

public class AuthRegistrationTests
{
    [Theory]
    [InlineData("PetOwner")]
    [InlineData("Assistant")]
    public async Task Register_ValidRequest_ShouldReturnToken(
        string role)
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = $"john.{role.ToLower()}@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = role
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var authResponse = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(authResponse);
        Assert.False(string.IsNullOrWhiteSpace(authResponse.Token));
        Assert.False(string.IsNullOrWhiteSpace(authResponse.UserId));
        Assert.Equal(request.Email, authResponse.Email);
        Assert.Equal(request.FirstName, authResponse.FirstName);
        Assert.Equal(request.LastName, authResponse.LastName);
        Assert.Contains(role, authResponse.Roles);
        Assert.True(authResponse.ExpiresAt > DateTime.UtcNow);
    }


    [Fact]
    public async Task Register_ExistingEmail_ShouldReturnConflict()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "duplicate@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "PetOwner"
        };

        var firstResponse = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);

        var secondResponse = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task Register_MismatchedPasswords_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "mismatch@example.com",
            Password = "Password123!",
            ConfirmPassword = "DifferentPassword123!",
            Role = "PetOwner"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("Admin")]
    [InlineData("Veterinarian")]
    public async Task Register_RestrictedRole_ShouldReturnBadRequest(
        string role)
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = $"restricted.{role.ToLower()}@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = role
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }


    [Fact]
    public async Task Register_EmptyFirstName_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new RegisterRequestDto
        {
            FirstName = string.Empty,
            LastName = "Doe",
            Email = "emptyname@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "PetOwner"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_InvalidEmail_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "invalid-email",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "PetOwner"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_EmptyPassword_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "emptypassword@example.com",
            Password = string.Empty,
            ConfirmPassword = string.Empty,
            Role = "PetOwner"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

}