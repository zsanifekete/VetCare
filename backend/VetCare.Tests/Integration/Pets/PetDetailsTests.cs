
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

public class PetDetailsTests
{
    [Fact]
    public async Task GetPetById_AsPetOwner_ShouldReturnOwnPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-details-owner@example.com");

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

        // Act
        var response = await client.GetAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var pet = await response.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);
        Assert.Equal(createdPet.Id, pet.Id);
        Assert.Equal(ownerAuth.UserId, pet.OwnerId);
        Assert.Equal("Bodri", pet.Name);
    }


    [Fact]
    public async Task GetPetById_AsPetOwner_ShouldNotReturnAnotherOwnersPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerA = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-details-owner-a@example.com");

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
            "pet-details-owner-b@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerB.Token);

        // Act
        var response = await client.GetAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    [Fact]
    public async Task GetPetById_AsPetOwner_ShouldReturnNotFoundForNonExistingPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-details-missing-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var nonExistingPetId = Guid.NewGuid();

        // Act
        var response = await client.GetAsync(
            $"/api/Pets/{nonExistingPetId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    [Fact]
    public async Task GetPetById_AsAssistant_ShouldReturnPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-details-assistant-owner@example.com");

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
            Email = "pet-details-assistant@example.com",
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
        var response = await client.GetAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var pet = await response.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);
        Assert.Equal(createdPet.Id, pet.Id);
        Assert.Equal(ownerAuth.UserId, pet.OwnerId);
        Assert.Equal("Bodri", pet.Name);
    }

    private static async Task<string> CreateVeterinarianAsync(
        VetCareWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        const string email = "pet-details-vet@example.com";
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
    public async Task GetPetById_AsVeterinarian_ShouldReturnPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-details-vet-owner@example.com");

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
            Email = "pet-details-vet@example.com",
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

        // Act
        var response = await client.GetAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var pet = await response.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);
        Assert.Equal(createdPet.Id, pet.Id);
        Assert.Equal(ownerAuth.UserId, pet.OwnerId);
        Assert.Equal("Bodri", pet.Name);
    }

}
