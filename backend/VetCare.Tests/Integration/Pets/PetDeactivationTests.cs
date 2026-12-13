
using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using VetCare.Infrastructure.Identity;

namespace VetCare.Tests.Integration.Pets;

public class PetDeactivationTests
{
    [Fact]
    public async Task DeactivatePet_AsPetOwner_ShouldDeactivateOwnPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-deactivation-owner@example.com");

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

        // Act
        var response = await client.DeleteAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync(
            $"/api/Pets/{createdPet.Id}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }


    [Fact]
    public async Task DeactivatePet_AsPetOwner_ShouldNotDeactivateAnotherOwnersPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerA = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-deactivation-owner-a@example.com");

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
            "pet-deactivation-owner-b@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerB.Token);

        // Act
        var response = await client.DeleteAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        // Verify that the pet is still accessible to its actual owner.
        OwnerTestHelper.SetBearerToken(client, ownerA.Token);

        var getResponse = await client.GetAsync(
            $"/api/Pets/{createdPet.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }


    [Fact]
    public async Task DeactivatePet_AsPetOwner_ShouldReturnNotFoundForNonExistingPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-deactivation-non-existing@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var nonExistingPetId = Guid.NewGuid();

        // Act
        var response = await client.DeleteAsync(
            $"/api/Pets/{nonExistingPetId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    [Fact]
    public async Task DeactivatePet_AsPetOwner_ShouldReturnNotFoundForAlreadyDeactivatedPet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-deactivation-already-inactive@example.com");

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

        // First deactivation
        var firstResponse = await client.DeleteAsync(
            $"/api/Pets/{createdPet.Id}");

        Assert.Equal(HttpStatusCode.NoContent, firstResponse.StatusCode);

        // Act - second deactivation
        var secondResponse = await client.DeleteAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, secondResponse.StatusCode);
    }


    [Fact]
    public async Task DeactivatePet_AsAssistant_ShouldDeactivatePet()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-deactivation-assistant-owner@example.com");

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
            Email = "pet-deactivation-assistant@example.com",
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
        var response = await client.DeleteAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }


    private static async Task<string> CreateVeterinarianAsync(
        VetCareWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        const string email = "pet-deactivation-vet@example.com";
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
    public async Task DeactivatePet_AsVeterinarian_ShouldReturnForbidden()
    {
        // Arrange
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "pet-deactivation-vet-owner@example.com");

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
            Email = "pet-deactivation-vet@example.com",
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
        var response = await client.DeleteAsync(
            $"/api/Pets/{createdPet.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

}
