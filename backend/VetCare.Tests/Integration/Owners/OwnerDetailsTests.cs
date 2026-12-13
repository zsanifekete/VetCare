using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Owners;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Owners;

public class OwnerDetailsTests
{
    [Fact]
    public async Task GetOwnerById_AsAdmin_ShouldReturnOwner()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "details@example.com");

        var loginRequest = new LoginRequestDto
        {
            Email = "admin@vetcare.test",
            Password = "TestAdmin123!"
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/Auth/login",
            loginRequest);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var adminAuth = await loginResponse.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(adminAuth);

        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var response = await client.GetAsync(
            $"/api/Owners/{ownerAuth.UserId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var owner = await response.Content
            .ReadFromJsonAsync<OwnerResponseDto>();

        Assert.NotNull(owner);
        Assert.Equal(ownerAuth.UserId, owner.Id);
        Assert.Equal("John", owner.FirstName);
        Assert.Equal("Doe", owner.LastName);
        Assert.Equal("details@example.com", owner.Email);
    }

    [Fact]
    public async Task GetOwnerById_NonExistingOwner_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var loginRequest = new LoginRequestDto
        {
            Email = "admin@vetcare.test",
            Password = "TestAdmin123!"
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/Auth/login",
            loginRequest);

        var adminAuth = await loginResponse.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(adminAuth);

        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var response = await client.GetAsync(
            "/api/Owners/non-existing-owner-id");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetOwnerById_AsPetOwner_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "detailsforbidden@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var response = await client.GetAsync(
            $"/api/Owners/{ownerAuth.UserId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetOwnerById_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "/api/Owners/some-owner-id");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}