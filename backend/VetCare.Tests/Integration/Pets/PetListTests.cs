
using System.Net;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;
using VetCare.Application.DTOs.Authentication;

namespace VetCare.Tests.Integration.Pets;

public class PetListTests
{
    [Fact]
    public async Task GetPets_AsPetOwner_ShouldReturnOnlyOwnPets()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerA = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-list-owner-a@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerA.Token);

        var ownerAPet = await CreatePetAsync(client, "Bodri");

        var ownerB = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-list-owner-b@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerB.Token);

        var ownerBPet = await CreatePetAsync(client, "Morzsi");

        // Act
        OwnerTestHelper.SetBearerToken(client, ownerA.Token);

        var response = await client.GetAsync("/api/Pets");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var pets = await response.Content
            .ReadFromJsonAsync<List<PetResponseDto>>();

        Assert.NotNull(pets);
        var pet = Assert.Single(pets);

        Assert.Equal(ownerAPet.Id, pet.Id);
        Assert.Equal("Bodri", pet.Name);
        Assert.NotEqual(ownerBPet.Id, pet.Id);
    }

    private static async Task<PetResponseDto> CreatePetAsync(
        HttpClient client,
        string name)
    {
        var request = new CreatePetRequestDto
        {
            Name = name,
            SpeciesId = DogSpeciesId,
            Gender = PetGender.Unknown
        };

        var response = await client.PostAsJsonAsync(
            "/api/Pets",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var pet = await response.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        return pet;
    }


    [Fact]
    public async Task GetPets_AsAssistant_ShouldReturnAllActivePets()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerA = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-list-assistant-owner-a@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerA.Token);

        var ownerAPet = await CreatePetAsync(client, "Bodri");

        var ownerB = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-list-assistant-owner-b@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerB.Token);

        var ownerBPet = await CreatePetAsync(client, "Morzsi");

        var assistantRequest = new RegisterRequestDto
        {
            FirstName = "Jane",
            LastName = "Assistant",
            Email = "pet-list-assistant@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            Role = "Assistant"
        };

        var assistantResponse = await client.PostAsJsonAsync(
            "/api/Auth/register",
            assistantRequest);

        Assert.Equal(HttpStatusCode.OK, assistantResponse.StatusCode);

        var assistantAuth = await assistantResponse.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(assistantAuth);

        OwnerTestHelper.SetBearerToken(client, assistantAuth.Token);

        // Act
        var response = await client.GetAsync("/api/Pets");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var pets = await response.Content
            .ReadFromJsonAsync<List<PetResponseDto>>();

        Assert.NotNull(pets);
        Assert.Equal(2, pets.Count);
        Assert.Contains(pets, pet => pet.Id == ownerAPet.Id);
        Assert.Contains(pets, pet => pet.Id == ownerBPet.Id);
    }

    [Fact]
    public async Task GetPets_AsAdmin_ShouldReturnOk()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var loginResponse = await client.PostAsJsonAsync(
            "/api/Auth/login",
            new LoginRequestDto
            {
                Email = "admin@vetcare.test",
                Password = "TestAdmin123!"
            });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var admin = await loginResponse.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(admin);
        OwnerTestHelper.SetBearerToken(client, admin.Token);

        var response = await client.GetAsync("/api/Pets");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }


    [Fact]
    public async Task GetPets_AsPetOwner_ShouldNotReturnInactivePets()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-list-inactive-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var activePet = await CreatePetAsync(client, "Bodri");
        var inactivePet = await CreatePetAsync(client, "Morzsi");

        // Deactivate the second pet.
        var deactivateResponse = await client.DeleteAsync(
            $"/api/Pets/{inactivePet.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deactivateResponse.StatusCode);

        // Act
        var response = await client.GetAsync("/api/Pets");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var pets = await response.Content
            .ReadFromJsonAsync<List<PetResponseDto>>();

        Assert.NotNull(pets);

        var pet = Assert.Single(pets);

        Assert.Equal(activePet.Id, pet.Id);
        Assert.DoesNotContain(pets, p => p.Id == inactivePet.Id);
    }

}
