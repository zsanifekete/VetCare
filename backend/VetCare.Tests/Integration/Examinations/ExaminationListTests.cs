
using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Examinations;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Examinations;

public class ExaminationListTests
{
    [Fact]
    public async Task GetExaminations_AsPetOwner_ShouldReturnOnlyOwnPetsExaminations()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Create the first owner and their pet.
        var firstOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "first-examination-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, firstOwnerAuth.Token);

        var firstPetRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var firstPetResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            firstPetRequest);

        Assert.Equal(HttpStatusCode.Created, firstPetResponse.StatusCode);

        var firstPet = await firstPetResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(firstPet);

        // Create the second owner and their pet.
        var secondOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "second-examination-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, secondOwnerAuth.Token);

        var secondPetRequest = new CreatePetRequestDto
        {
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var secondPetResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            secondPetRequest);

        Assert.Equal(HttpStatusCode.Created, secondPetResponse.StatusCode);

        var secondPet = await secondPetResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(secondPet);

        // Authenticate as a veterinarian.
        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        // Create an examination for the first pet.
        var firstExaminationRequest = new CreateExaminationRequestDto
        {
            PetId = firstPet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-10),
            ExaminationType = ExaminationType.General,
            Diagnosis = "First pet diagnosis"
        };

        var firstExaminationResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            firstExaminationRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            firstExaminationResponse.StatusCode);

        // Create an examination for the second pet.
        var secondExaminationRequest = new CreateExaminationRequestDto
        {
            PetId = secondPet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.Vaccination,
            Diagnosis = "Second pet diagnosis"
        };

        var secondExaminationResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            secondExaminationRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            secondExaminationResponse.StatusCode);

        // Authenticate as the first owner.
        OwnerTestHelper.SetBearerToken(client, firstOwnerAuth.Token);

        // Retrieve examinations.
        var response = await client.GetAsync("/api/Examinations");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var examinations = await response.Content
            .ReadFromJsonAsync<List<ExaminationResponseDto>>();

        Assert.NotNull(examinations);
        Assert.Single(examinations);
        Assert.Equal(firstPet.Id, examinations[0].PetId);
        Assert.Equal("First pet diagnosis", examinations[0].Diagnosis);
    }


    [Fact]
    public async Task GetExaminationById_AsPetOwner_ShouldReturnNotFoundForAnotherOwnersExamination()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Create the first owner and their pet.
        var firstOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-owner-one@example.com");

        OwnerTestHelper.SetBearerToken(client, firstOwnerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        // Create an examination as a veterinarian.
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
            Diagnosis = "Private examination"
        };

        var examinationResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            examinationRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            examinationResponse.StatusCode);

        var examination = await examinationResponse.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(examination);

        // Authenticate as another owner.
        var secondOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-owner-two@example.com");

        OwnerTestHelper.SetBearerToken(client, secondOwnerAuth.Token);

        // Attempt to access another owner's examination.
        var response = await client.GetAsync(
            $"/api/Examinations/{examination.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }


    [Fact]
    public async Task GetExaminationById_AsPetOwner_ShouldReturnOwnExamination()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Register an owner and create a pet.
        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-details-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Luna",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        // Register a veterinarian.
        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        // Create an examination.
        var examinationRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Healthy condition",
            Treatment = "No treatment required",
            Notes = "Routine check-up"
        };

        var examinationResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            examinationRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            examinationResponse.StatusCode);

        var examination = await examinationResponse.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(examination);

        // Authenticate as the owner.
        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        // Retrieve the examination details.
        var response = await client.GetAsync(
            $"/api/Examinations/{examination.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(result);
        Assert.Equal(examination.Id, result.Id);
        Assert.Equal(pet.Id, result.PetId);
        Assert.Equal("Healthy condition", result.Diagnosis);
        Assert.Equal("No treatment required", result.Treatment);
        Assert.Equal("Routine check-up", result.Notes);
    }


    [Fact]
    public async Task GetExaminationById_WithNonExistingId_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-not-found-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var response = await client.GetAsync(
            $"/api/Examinations/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetExaminations_AsAssistant_ShouldReturnAllExaminations()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Register an owner and create a pet.
        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-list-assistant-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        // Register a veterinarian and create an examination.
        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var createRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-10),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Routine examination"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        // Register an assistant.
        var assistantAuth = await ExaminationTestHelper.RegisterAssistantAsync(
            client,
            "examination-list-assistant@example.com");

        ExaminationTestHelper.SetBearerToken(client, assistantAuth.Token);

        // Retrieve examinations as assistant.
        var response = await client.GetAsync("/api/Examinations");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var examinations = await response.Content
            .ReadFromJsonAsync<List<ExaminationResponseDto>>();

        Assert.NotNull(examinations);
        Assert.Single(examinations);
        Assert.Equal(pet.Id, examinations[0].PetId);
    }


    [Fact]
    public async Task GetExaminations_AsVeterinarian_ShouldReturnAllExaminations()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Register an owner and create a pet.
        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-list-vet-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Luna",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        // Register two veterinarians.
        var firstVeterinarian =
            await ExaminationTestHelper.RegisterVeterinarianAsync(
                factory,
                "first-veterinarian@example.com");

        var secondVeterinarian =
            await ExaminationTestHelper.RegisterVeterinarianAsync(
                factory,
                "second-veterinarian@example.com");

        // Create an examination as the first veterinarian.
        ExaminationTestHelper.SetBearerToken(
            client,
            firstVeterinarian.Token);

        var createRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-10),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Routine examination"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        // Retrieve examinations as the second veterinarian.
        ExaminationTestHelper.SetBearerToken(
            client,
            secondVeterinarian.Token);

        var response = await client.GetAsync("/api/Examinations");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var examinations = await response.Content
            .ReadFromJsonAsync<List<ExaminationResponseDto>>();

        Assert.NotNull(examinations);
        Assert.Single(examinations);
        Assert.Equal(pet.Id, examinations[0].PetId);
        Assert.Equal(
            firstVeterinarian.UserId,
            examinations[0].VeterinarianId);
    }


    [Fact]
    public async Task GetExaminations_AsAdmin_ShouldReturnAllExaminations()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Register an owner and create a pet.
        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-list-admin-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Morzsi",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        // Register a veterinarian and create an examination.
        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var createRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-10),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Routine examination"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        // Authenticate as the seeded admin.
        var adminLoginResponse = await client.PostAsJsonAsync(
    "/api/Auth/login",
    new LoginRequestDto
    {
        Email = "admin@vetcare.test",
        Password = "TestAdmin123!"
    });

        Assert.Equal(HttpStatusCode.OK, adminLoginResponse.StatusCode);

        var adminAuth = await adminLoginResponse.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(adminAuth);

        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var response = await client.GetAsync("/api/Examinations");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var examinations = await response.Content
            .ReadFromJsonAsync<List<ExaminationResponseDto>>();

        Assert.NotNull(examinations);
        Assert.Single(examinations);
        Assert.Equal(pet.Id, examinations[0].PetId);
    }


    [Fact]
    public async Task GetExaminations_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/Examinations");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

}
