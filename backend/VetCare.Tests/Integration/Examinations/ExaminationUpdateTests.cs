
using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Examinations;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Examinations;

public class ExaminationUpdateTests
{
    [Fact]
    public async Task UpdateExamination_AsVeterinarian_ShouldUpdateExamination()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        // Register an owner and create a pet.
        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-update-owner@example.com");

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

        // Register a veterinarian.
        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        // Create an examination.
        var createRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-10),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Initial diagnosis",
            Treatment = "Initial treatment",
            Notes = "Initial notes"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var examination = await createResponse.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(examination);

        // Update the examination.
        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.FollowUp,
            Diagnosis = "Updated diagnosis",
            Treatment = "Updated treatment",
            Notes = "Updated notes"
        };

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/Examinations/{examination.Id}",
            updateRequest);

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updatedExamination = await updateResponse.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(updatedExamination);
        Assert.Equal(examination.Id, updatedExamination.Id);
        Assert.Equal(pet.Id, updatedExamination.PetId);

        // The original veterinarian must remain unchanged.
        Assert.Equal(
            veterinarianAuth.UserId,
            updatedExamination.VeterinarianId);

        Assert.Equal(ExaminationType.FollowUp, updatedExamination.ExaminationType);
        Assert.Equal("Updated diagnosis", updatedExamination.Diagnosis);
        Assert.Equal("Updated treatment", updatedExamination.Treatment);
        Assert.Equal("Updated notes", updatedExamination.Notes);
        Assert.NotNull(updatedExamination.UpdatedAt);
    }

    [Fact]
    public async Task UpdateExamination_AsPetOwner_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-update-owner-forbidden@example.com");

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
            Diagnosis = "Initial diagnosis"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var examination = await createResponse.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(examination);

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.FollowUp,
            Diagnosis = "Unauthorized update"
        };

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/Examinations/{examination.Id}",
            updateRequest);

        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_AsAssistant_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-update-assistant-owner@example.com");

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
            Diagnosis = "Initial diagnosis"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var examination = await createResponse.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(examination);

        var assistantAuth = await ExaminationTestHelper.RegisterAssistantAsync(
            client,
            "examination-update-assistant@example.com");

        ExaminationTestHelper.SetBearerToken(client, assistantAuth.Token);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.FollowUp,
            Diagnosis = "Unauthorized update"
        };

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/Examinations/{examination.Id}",
            updateRequest);

        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_WithNonExistingId_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Updated diagnosis"
        };

        var response = await client.PutAsJsonAsync(
            $"/api/Examinations/{Guid.NewGuid()}",
            updateRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_WithFutureDate_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-future-date-owner@example.com");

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

        OwnerTestHelper.SetBearerToken(client, veterinarianAuth.Token);

        var createRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-10),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Initial diagnosis"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var examination = await createResponse.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(examination);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddDays(1),
            ExaminationType = ExaminationType.FollowUp,
            Diagnosis = "Future examination"
        };

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/Examinations/{examination.Id}",
            updateRequest);

        Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_WithNonUtcDate_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "examination-non-utc-owner@example.com");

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

        OwnerTestHelper.SetBearerToken(client, veterinarianAuth.Token);

        var createRequest = new CreateExaminationRequestDto
        {
            PetId = pet.Id,
            ExaminationDate = DateTime.UtcNow.AddMinutes(-10),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Initial diagnosis"
        };

        var createResponse = await client.PostAsJsonAsync(
            "/api/Examinations",
            createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var examination = await createResponse.Content
            .ReadFromJsonAsync<ExaminationResponseDto>();

        Assert.NotNull(examination);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.SpecifyKind(
                DateTime.Now.AddMinutes(-5),
                DateTimeKind.Local),
            ExaminationType = ExaminationType.FollowUp,
            Diagnosis = "Non-UTC date"
        };

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/Examinations/{examination.Id}",
            updateRequest);

        Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Unauthorized update"
        };

        var response = await client.PutAsJsonAsync(
            $"/api/Examinations/{Guid.NewGuid()}",
            updateRequest);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_WithInvalidExaminationType_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = (ExaminationType)999,
            Diagnosis = "Invalid examination type"
        };

        var response = await client.PutAsJsonAsync(
            $"/api/Examinations/{Guid.NewGuid()}",
            updateRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_WithTooLongDiagnosis_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Diagnosis = new string('A', 2001)
        };

        var response = await client.PutAsJsonAsync(
            $"/api/Examinations/{Guid.NewGuid()}",
            updateRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_WithTooLongTreatment_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Treatment = new string('A', 2001)
        };

        var response = await client.PutAsJsonAsync(
            $"/api/Examinations/{Guid.NewGuid()}",
            updateRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateExamination_WithTooLongNotes_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var veterinarianAuth =
            await ExaminationTestHelper.RegisterVeterinarianAsync(factory);

        ExaminationTestHelper.SetBearerToken(
            client,
            veterinarianAuth.Token);

        var updateRequest = new UpdateExaminationRequestDto
        {
            ExaminationDate = DateTime.UtcNow.AddMinutes(-5),
            ExaminationType = ExaminationType.General,
            Notes = new string('A', 4001)
        };

        var response = await client.PutAsJsonAsync(
            $"/api/Examinations/{Guid.NewGuid()}",
            updateRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
