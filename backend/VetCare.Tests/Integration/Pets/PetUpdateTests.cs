
using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;
using VetCare.Application.DTOs.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using VetCare.Infrastructure.Identity;

namespace VetCare.Tests.Integration.Pets;

public class PetUpdateTests
{
    [Fact]
    public async Task UpdatePet_AsPetOwner_ShouldUpdateOwnPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-update-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var createRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Labrador"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdPet = await createResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(createdPet);

        var updateRequest = new UpdatePetRequestDto
        {
            Name = "Max",
            Species = createdPet.Species,
            Gender = PetGender.Male,
            Breed = "Golden Retriever",
            DateOfBirth = new DateOnly(2020, 5, 10),
            Weight = 30.5m,
            Color = "Golden",
            MicrochipNumber = null
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/Pets/{createdPet.Id}",
            updateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updatedPet = await response.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(updatedPet);
        Assert.Equal(createdPet.Id, updatedPet.Id);
        Assert.Equal(ownerAuth.UserId, updatedPet.OwnerId);
        Assert.Equal("Max", updatedPet.Name);
        Assert.Equal(PetGender.Male, updatedPet.Gender);
        Assert.Equal("Golden Retriever", updatedPet.Breed);
        Assert.Equal(30.5m, updatedPet.Weight);
        Assert.Equal("Golden", updatedPet.Color);
        Assert.NotNull(updatedPet.UpdatedAt);
    }


    [Fact]
    public async Task UpdatePet_AsPetOwner_ShouldNotUpdateAnotherOwnersPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerA = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-update-owner-a@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerA.Token);

        var createRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdPet = await createResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(createdPet);

        var ownerB = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-update-owner-b@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerB.Token);

        var updateRequest = new UpdatePetRequestDto
        {
            Name = "Modified",
            Species = createdPet.Species,
            Gender = PetGender.Unknown
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/Pets/{createdPet.Id}",
            updateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    [Fact]
    public async Task UpdatePet_AsPetOwner_ShouldReturnNotFoundForNonExistingPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-update-missing-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var updateRequest = new UpdatePetRequestDto
        {
            Name = "Modified",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var nonExistingPetId = Guid.NewGuid();

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/Pets/{nonExistingPetId}",
            updateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    [Fact]
    public async Task UpdatePet_WithDuplicateMicrochipNumber_ShouldReturnConflict()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-update-microchip-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var firstPetRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            MicrochipNumber = "111111111111111"
        };

        var firstPetResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            firstPetRequest);

        Assert.Equal(HttpStatusCode.Created, firstPetResponse.StatusCode);

        var firstPet = await firstPetResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(firstPet);

        var secondPetRequest = new CreatePetRequestDto
        {
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            MicrochipNumber = "222222222222222"
        };

        var secondPetResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            secondPetRequest);

        Assert.Equal(HttpStatusCode.Created, secondPetResponse.StatusCode);

        var secondPet = await secondPetResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(secondPet);

        var updateRequest = new UpdatePetRequestDto
        {
            Name = "Morzsi",
            Species = secondPet.Species,
            Gender = PetGender.Unknown,
            MicrochipNumber = firstPet.MicrochipNumber
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/Pets/{secondPet.Id}",
            updateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }


    [Fact]
    public async Task UpdatePet_AsAssistant_ShouldUpdatePet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-update-assistant-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var createRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdPet = await createResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(createdPet);

        var assistantRequest = new RegisterRequestDto
        {
            FirstName = "Jane",
            LastName = "Assistant",
            Email = "pet-update-assistant@example.com",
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

        var updateRequest = new UpdatePetRequestDto
        {
            Name = "Max",
            Species = createdPet.Species,
            Gender = PetGender.Male,
            Breed = "Golden Retriever"
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/Pets/{createdPet.Id}",
            updateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updatedPet = await response.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(updatedPet);
        Assert.Equal(createdPet.Id, updatedPet.Id);
        Assert.Equal(ownerAuth.UserId, updatedPet.OwnerId);
        Assert.Equal("Max", updatedPet.Name);
        Assert.Equal(PetGender.Male, updatedPet.Gender);
        Assert.Equal("Golden Retriever", updatedPet.Breed);
    }


    private static async Task<string> CreateVeterinarianAsync(
        VetCareWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        const string email = "pet-update-vet@example.com";
        const string password = "Password123!";

        var veterinarian = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "John",
            LastName = "Veterinarian",
            IsActive = true
        };

        var createResult = await userManager.CreateAsync(
            veterinarian,
            password);

        Assert.True(
            createResult.Succeeded,
            string.Join(" ", createResult.Errors.Select(e => e.Description)));

        var roleResult = await userManager.AddToRoleAsync(
            veterinarian,
            "Veterinarian");

        Assert.True(
            roleResult.Succeeded,
            string.Join(" ", roleResult.Errors.Select(e => e.Description)));

        return password;
    }


    [Fact]
    public async Task UpdatePet_AsVeterinarian_ShouldReturnForbidden()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-update-vet-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var createRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdPet = await createResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(createdPet);

        var password = await CreateVeterinarianAsync(factory);

        var loginRequest = new LoginRequestDto
        {
            Email = "pet-update-vet@example.com",
            Password = password
        };

        var loginResponse = await client.PostAsJsonAsync(
            "/api/Auth/login",
            loginRequest);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var veterinarianAuth = await loginResponse.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(veterinarianAuth);

        OwnerTestHelper.SetBearerToken(client, veterinarianAuth.Token);

        var updateRequest = new UpdatePetRequestDto
        {
            Name = "Modified",
            Species = createdPet.Species,
            Gender = PetGender.Unknown
        };

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/Pets/{createdPet.Id}",
            updateRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

}
