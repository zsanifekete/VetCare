
using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Examinations;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Examinations;

public class ExaminationCreationTests
{
    [Fact]
    public async Task CreateExamination_AsVeterinarian_ShouldCreateExamination()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Arrange: create a pet owner and a pet.
        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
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

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        // Arrange: authenticate as a veterinarian.
        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var examinationRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Healthy",
            Treatment = "No treatment required",
            Notes = "Routine examination"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/Examinations",
            examinationRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var examination = await response.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(examination);
        Assert.Equal(pet.Id, examination.PetId);
        Assert.Equal(
            veterinarianAuth.UserId,
            examination.VeterinarianId);
        Assert.Equal(
            ExaminationType.General,
            examination.ExaminationType);
        Assert.Equal("Healthy", examination.Diagnosis);
        Assert.Equal(
            "No treatment required",
            examination.Treatment);
        Assert.Equal(
            "Routine examination",
            examination.Notes);
    }

    [Fact]
    public async Task CreateExamination_AsPetOwner_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-forbidden-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var request = new CreateExaminationRequestDto
        {
            PetId = Guid.NewGuid(),
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Test diagnosis"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Examinations",
            request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }


    [Fact]
    public async Task CreateExamination_AsAssistant_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var assistantAuth = await ExaminationTestHelper.RegisterAssistantAsync(
            client,
            "examination-assistant@example.com");

        ExaminationTestHelper.SetBearerToken(
            client,
            assistantAuth.Token);

        var request = new CreateExaminationRequestDto
        {
            PetId = Guid.NewGuid(),
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Test diagnosis"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Examinations",
            request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }


    [Fact]
    public async Task CreateExamination_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new CreateExaminationRequestDto
        {
            PetId = Guid.NewGuid(),
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Test diagnosis"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Examinations",
            request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }


    [Fact]
    public async Task CreateExamination_WithNonExistingPet_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var request = new CreateExaminationRequestDto
        {
            PetId = Guid.NewGuid(),
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Test diagnosis"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Examinations",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }


    [Fact]
    public async Task CreateExamination_WithInactivePet_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Create an owner.
        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "inactive-examination-pet-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        // Create a pet.
        var petRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Labrador",
            DateOfBirth = new DateOnly(2020, 5, 10),
            Weight = 25.5m,
            Color = "Golden",
            MicrochipNumber = "123456789012346"
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        // Deactivate the pet.
        var deactivateResponse = await client.DeleteAsync(
        $"/api/Pets/{pet.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deactivateResponse.StatusCode);

        // Authenticate as a veterinarian.
        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var examinationRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Test diagnosis"
        };

        // Attempt to create an examination for an inactive pet.
        var response = await client.PostAsJsonAsync(
            "/api/Examinations",
            examinationRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }


}
