using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Owners;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Owners;

public class OwnerProfileTests
{
    [Fact]
    public async Task GetMyProfile_AuthenticatedOwner_ShouldReturnProfile()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var authResponse = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "profile@example.com");

        OwnerTestHelper.SetBearerToken(client, authResponse.Token);

        var response = await client.GetAsync("/api/Owners/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var owner = await response.Content
            .ReadFromJsonAsync<OwnerResponseDto>();

        Assert.NotNull(owner);
        Assert.Equal(authResponse.UserId, owner.Id);
        Assert.Equal("John", owner.FirstName);
        Assert.Equal("Doe", owner.LastName);
        Assert.Equal("profile@example.com", owner.Email);
        Assert.True(owner.IsActive);
    }

    [Fact]
    public async Task UpdateMyProfile_ValidRequest_ShouldUpdateProfile()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var authResponse = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "updateprofile@example.com");

        OwnerTestHelper.SetBearerToken(client, authResponse.Token);

        var request = new UpdateOwnerRequestDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            PhoneNumber = "+36301234567"
        };

        var response = await client.PutAsJsonAsync(
            "/api/Owners/me",
            request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var owner = await response.Content
            .ReadFromJsonAsync<OwnerResponseDto>();

        Assert.NotNull(owner);
        Assert.Equal(authResponse.UserId, owner.Id);
        Assert.Equal("Jane", owner.FirstName);
        Assert.Equal("Smith", owner.LastName);
        Assert.Equal("+36301234567", owner.PhoneNumber);
        Assert.Equal("updateprofile@example.com", owner.Email);
    }

    [Fact]
    public async Task UpdateMyProfile_EmptyFirstName_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var authResponse = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "invalidprofile@example.com");

        OwnerTestHelper.SetBearerToken(client, authResponse.Token);

        var request = new UpdateOwnerRequestDto
        {
            FirstName = string.Empty,
            LastName = "Smith",
            PhoneNumber = null
        };

        var response = await client.PutAsJsonAsync(
            "/api/Owners/me",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetMyProfile_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/Owners/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}