using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Owners;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Owners;

public class OwnerPetCountTests
{
    [Fact]
    public async Task GetOwners_ShouldReturnCorrectPetCount()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Arrange: gazdi regisztrálása
        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "petcount@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        // Két kisállat létrehozása
        var firstPet = await CreatePetAsync(client, "Bodri");
        var secondPet = await CreatePetAsync(client, "Morzsi");

        // Act: Admin bejelentkezése
        var adminAuth = await LoginAsAdminAsync(client);

        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var firstResponse = await client.GetAsync("/api/Owners");

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);

        var firstOwners = await firstResponse.Content
            .ReadFromJsonAsync<List<OwnerListItemDto>>();

        Assert.NotNull(firstOwners);

        var ownerBeforeDeactivation = Assert.Single(
            firstOwners.Where(x => x.Id == ownerAuth.UserId));

        // Assert: két aktív kisállat
        Assert.Equal(2, ownerBeforeDeactivation.PetCount);

        // Arrange: az egyik kisállat deaktiválása
        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var deactivateResponse = await client.DeleteAsync(
            $"/api/Pets/{firstPet.Id}");

        Assert.Equal(
            HttpStatusCode.NoContent,
            deactivateResponse.StatusCode);

        // Act: gazdilista ismételt lekérése Admin jogosultsággal
        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var secondResponse = await client.GetAsync("/api/Owners");

        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);

        var secondOwners = await secondResponse.Content
            .ReadFromJsonAsync<List<OwnerListItemDto>>();

        Assert.NotNull(secondOwners);

        var ownerAfterDeactivation = Assert.Single(
            secondOwners.Where(x => x.Id == ownerAuth.UserId));

        // Assert: csak egy aktív kisállat számít bele
        Assert.Equal(1, ownerAfterDeactivation.PetCount);
    }

    private static async Task<PetResponseDto> CreatePetAsync(
        HttpClient client,
        string name)
    {
        var request = new CreatePetRequestDto
        {
            Name = name,
            Species = Enum.GetValues<PetSpecies>().First()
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

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var authResponse = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(authResponse);

        return authResponse;
    }
}