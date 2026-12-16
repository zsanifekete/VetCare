using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Owners;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Owners;

public class OwnerManagementTests
{
    [Fact]
    public async Task UpdateOwner_AsAdmin_ShouldUpdateOwner()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "adminupdate@example.com");

        var adminAuth = await LoginAsAdminAsync(client);

        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var request = new UpdateOwnerRequestDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            PhoneNumber = "+36301234567"
        };

        var response = await client.PutAsJsonAsync(
            $"/api/Owners/{ownerAuth.UserId}",
            request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var owner = await response.Content
            .ReadFromJsonAsync<OwnerResponseDto>();

        Assert.NotNull(owner);
        Assert.Equal("Jane", owner.FirstName);
        Assert.Equal("Smith", owner.LastName);
        Assert.Equal("+36301234567", owner.PhoneNumber);
    }

    [Fact]
    public async Task UpdateOwner_AsPetOwner_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "forbiddenupdate@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var request = new UpdateOwnerRequestDto
        {
            FirstName = "Jane",
            LastName = "Smith"
        };

        var response = await client.PutAsJsonAsync(
            $"/api/Owners/{ownerAuth.UserId}",
            request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeactivateOwner_AsAdmin_ShouldDeactivateOwner()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "deactivate@example.com");

        var adminAuth = await LoginAsAdminAsync(client);

        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var response = await client.PatchAsync(
            $"/api/Owners/{ownerAuth.UserId}/deactivate",
            null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var ownerResponse = await client.GetAsync(
            $"/api/Owners/{ownerAuth.UserId}");

        Assert.Equal(HttpStatusCode.OK, ownerResponse.StatusCode);

        var owner = await ownerResponse.Content
            .ReadFromJsonAsync<OwnerResponseDto>();

        Assert.NotNull(owner);
        Assert.False(owner.IsActive);
    }

    [Fact]
    public async Task DeactivateOwner_AsPetOwner_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "forbiddendeactivate@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var response = await client.PatchAsync(
            $"/api/Owners/{ownerAuth.UserId}/deactivate",
            null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeactivateOwner_AlreadyInactive_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "alreadyinactive@example.com");

        var adminAuth = await LoginAsAdminAsync(client);

        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var firstResponse = await client.PatchAsync(
            $"/api/Owners/{ownerAuth.UserId}/deactivate",
            null);

        Assert.Equal(HttpStatusCode.NoContent, firstResponse.StatusCode);

        var secondResponse = await client.PatchAsync(
            $"/api/Owners/{ownerAuth.UserId}/deactivate",
            null);

        Assert.Equal(HttpStatusCode.NotFound, secondResponse.StatusCode);
    }

    [Fact]
    public async Task ReactivateOwner_AsAdmin_ShouldRestoreAccountAccess()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();
        var adminAuth = await LoginAsAdminAsync(client);
        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);
        var inviteResponse = await client.PostAsJsonAsync(
            "/api/Owners/invitations",
            new InviteOwnerRequestDto
            {
                FirstName = "Jane",
                LastName = "Doe",
                Email = "reactivate@example.com"
            });
        Assert.Equal(HttpStatusCode.Accepted, inviteResponse.StatusCode);
        var owner = await inviteResponse.Content.ReadFromJsonAsync<OwnerResponseDto>();
        Assert.NotNull(owner);

        var deactivateResponse = await client.PatchAsync(
            $"/api/Owners/{owner.Id}/deactivate",
            null);
        var reactivateResponse = await client.PatchAsync(
            $"/api/Owners/{owner.Id}/reactivate",
            null);

        Assert.Equal(HttpStatusCode.NoContent, deactivateResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, reactivateResponse.StatusCode);

        var ownerResponse = await client.GetAsync($"/api/Owners/{owner.Id}");
        Assert.Equal(HttpStatusCode.OK, ownerResponse.StatusCode);
        var ownerDetails = await ownerResponse.Content.ReadFromJsonAsync<OwnerResponseDto>();
        Assert.NotNull(ownerDetails);
        Assert.True(ownerDetails.IsActive);
    }

    private static async Task<AuthResponseDto> LoginAsAdminAsync(
        HttpClient client)
    {
        var request = new LoginRequestDto
        {
            Email = "admin@vetcare.test",
            Password = "TestAdmin123!"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/login",
            request);

        response.EnsureSuccessStatusCode();

        var authResponse = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(authResponse);

        return authResponse;
    }
}