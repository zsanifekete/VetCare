using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Owners;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Owners;

public class OwnerListTests
{
    [Fact]
    public async Task GetOwners_AsAdmin_ShouldReturnOwnersWithPetCount()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var adminRequest = new LoginRequestDto
        {
            Email = "admin@vetcare.test",
            Password = "TestAdmin123!"
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/Auth/login",
            adminRequest);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var adminAuth = await loginResponse.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(adminAuth);

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "listowner@example.com");

        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var response = await client.GetAsync("/api/Owners");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var owners = await response.Content
            .ReadFromJsonAsync<List<OwnerListItemDto>>();

        Assert.NotNull(owners);

        var owner = Assert.Single(
            owners.Where(x => x.Id == ownerAuth.UserId));

        Assert.Equal("John", owner.FirstName);
        Assert.Equal("Doe", owner.LastName);
        Assert.Equal("listowner@example.com", owner.Email);
        Assert.Equal(0, owner.PetCount);
        Assert.True(owner.IsActive);
    }

    [Fact]
    public async Task GetOwners_AsPetOwner_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var authResponse = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "forbiddenlist@example.com");

        OwnerTestHelper.SetBearerToken(client, authResponse.Token);

        var response = await client.GetAsync("/api/Owners");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetOwners_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/Owners");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}