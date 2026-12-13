using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Auth;

public class AuthLoginTests
{
    [Theory]
    [InlineData("PetOwner")]
    [InlineData("Assistant")]
    public async Task Login_ValidCredentials_ShouldReturnToken(string role)
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var registerRequest = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = $"login.{role.ToLower()}@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = role
        };

        var registerResponse = await client.PostAsJsonAsync(
            "/api/Auth/register",
            registerRequest);

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var loginRequest = new LoginRequestDto
        {
            Email = registerRequest.Email,
            Password = registerRequest.Password
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/Auth/login",
            loginRequest);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var authResponse = await loginResponse.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(authResponse);
        Assert.False(string.IsNullOrWhiteSpace(authResponse.Token));
        Assert.False(string.IsNullOrWhiteSpace(authResponse.UserId));
        Assert.Equal(registerRequest.Email, authResponse.Email);
        Assert.Equal(registerRequest.FirstName, authResponse.FirstName);
        Assert.Equal(registerRequest.LastName, authResponse.LastName);
        Assert.Contains(role, authResponse.Roles);
        Assert.True(authResponse.ExpiresAt > DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_InvalidPassword_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var registerRequest = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "wrongpassword@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "PetOwner"
        };

        await client.PostAsJsonAsync("/api/Auth/register", registerRequest);

        var loginRequest = new LoginRequestDto
        {
            Email = registerRequest.Email,
            Password = "WrongPassword123!"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/login",
            loginRequest);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_NonExistingUser_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new LoginRequestDto
        {
            Email = "nonexisting@example.com",
            Password = "Password123!"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/login",
            request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_EmptyEmail_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new LoginRequestDto
        {
            Email = string.Empty,
            Password = "Password123!"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/login",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_InvalidEmail_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new LoginRequestDto
        {
            Email = "invalid-email",
            Password = "Password123!"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/login",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_EmptyPassword_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new LoginRequestDto
        {
            Email = "user@example.com",
            Password = string.Empty
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/login",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}