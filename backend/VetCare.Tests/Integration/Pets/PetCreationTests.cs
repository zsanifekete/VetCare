
using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Pets;

public class PetCreationTests
{
    [Fact]
    public async Task CreatePet_AsPetOwner_ShouldCreatePetForAuthenticatedOwner()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "petcreation@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var request = CreateValidRequest();

        var response = await client.PostAsJsonAsync(
            "/api/Pets",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var pet = await response.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);
        Assert.Equal(ownerAuth.UserId, pet.OwnerId);
        Assert.Equal("Bodri", pet.Name);
        Assert.True(pet.IsActive);
    }

    [Fact]
    public async Task CreatePet_AsPetOwnerWithAnotherOwnerId_ShouldUseAuthenticatedOwnerId()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "petowner-manipulation@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var request = CreateValidRequest();
        request.OwnerId = "another-owner-id";

        var response = await client.PostAsJsonAsync(
            "/api/Pets",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var pet = await response.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);
        Assert.Equal(ownerAuth.UserId, pet.OwnerId);
        Assert.NotEqual(request.OwnerId, pet.OwnerId);
    }

    [Fact]
    public async Task CreatePet_AsAssistant_ShouldCreatePetForSpecifiedOwner()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "assistant-pet-owner@example.com");

        var assistantAuth = await RegisterAssistantAsync(client);

        OwnerTestHelper.SetBearerToken(client, assistantAuth.Token);

        var request = CreateValidRequest();
        request.OwnerId = ownerAuth.UserId;

        var response = await client.PostAsJsonAsync(
            "/api/Pets",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var pet = await response.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);
        Assert.Equal(ownerAuth.UserId, pet.OwnerId);
        Assert.Equal("Bodri", pet.Name);
    }

    [Fact]
    public async Task CreatePet_AsAssistantWithNonExistingOwner_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var assistantAuth = await RegisterAssistantAsync(client);

        OwnerTestHelper.SetBearerToken(client, assistantAuth.Token);

        var request = CreateValidRequest();
        request.OwnerId = "non-existing-owner-id";

        var response = await client.PostAsJsonAsync(
            "/api/Pets",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreatePet_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = CreateValidRequest();

        var response = await client.PostAsJsonAsync(
            "/api/Pets",
            request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<AuthResponseDto> RegisterAssistantAsync(
        HttpClient client)
    {
        var request = new RegisterRequestDto
        {
            FirstName = "Jane",
            LastName = "Assistant",
            Email = "assistant-pet@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "Assistant"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Auth/register",
            request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(auth);

        return auth;
    }

    private static CreatePetRequestDto CreateValidRequest()
    {
        return new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Labrador",
            DateOfBirth = new DateOnly(2020, 5, 10),
            Weight = 25.5m,
            Color = "Golden",
            MicrochipNumber = "123456789012345"
        };
    }
}
