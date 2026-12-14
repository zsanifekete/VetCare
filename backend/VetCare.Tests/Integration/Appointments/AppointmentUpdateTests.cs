
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using VetCare.Application.DTOs.Appointments;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Infrastructure.Identity;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Appointments;

public class AppointmentUpdateTests
{
    [Fact]
    public async Task UpdateAppointment_AsAssistant_ShouldUpdateAppointment()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var assistantClient = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                assistantClient,
                "update-assistant@example.com");

        OwnerTestHelper.SetBearerToken(
            assistantClient,
            assistantAuth.Token);

        var request = CreateUpdateRequest(
            data.VeterinarianId,
            DateTime.UtcNow.AddDays(20));

        var response = await assistantClient.PutAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}",
            request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var appointment = await response.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        Assert.NotNull(appointment);
        Assert.Equal(data.AppointmentId, appointment.Id);
        Assert.Equal(data.VeterinarianId, appointment.VeterinarianId);
        Assert.Equal(request.AppointmentType, appointment.AppointmentType);
        Assert.Equal(request.Reason, appointment.Reason);
        Assert.Equal(request.Notes, appointment.Notes);
        Assert.Equal(request.StartAt, appointment.StartAt);
        Assert.Equal(request.EndAt, appointment.EndAt);
        Assert.NotNull(appointment.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAppointment_AsAdmin_ShouldUpdateAppointment()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var adminClient = factory.CreateClient();

        var adminAuth = await LoginAdminAsync(adminClient);

        OwnerTestHelper.SetBearerToken(
            adminClient,
            adminAuth.Token);

        var request = CreateUpdateRequest(
            data.VeterinarianId,
            DateTime.UtcNow.AddDays(21));

        var response = await adminClient.PutAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}",
            request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var appointment = await response.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        Assert.NotNull(appointment);
        Assert.Equal(data.AppointmentId, appointment.Id);
        Assert.Equal(request.Reason, appointment.Reason);
        Assert.Equal(request.Notes, appointment.Notes);
    }

    [Fact]
    public async Task UpdateAppointment_AsPetOwner_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var ownerClient = factory.CreateClient();

        OwnerTestHelper.SetBearerToken(
            ownerClient,
            data.OwnerToken);

        var request = CreateUpdateRequest(
            data.VeterinarianId,
            DateTime.UtcNow.AddDays(22));

        var response = await ownerClient.PutAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}",
            request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAppointment_AsVeterinarian_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var veterinarianClient = factory.CreateClient();

        OwnerTestHelper.SetBearerToken(
            veterinarianClient,
            data.VeterinarianToken);

        var request = CreateUpdateRequest(
            data.VeterinarianId,
            DateTime.UtcNow.AddDays(23));

        var response = await veterinarianClient.PutAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}",
            request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAppointment_NonExistingAppointment_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();

        using var assistantClient = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                assistantClient,
                "update-not-found-assistant@example.com");

        OwnerTestHelper.SetBearerToken(
            assistantClient,
            assistantAuth.Token);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "update-not-found-veterinarian@example.com");

        var request = CreateUpdateRequest(
            veterinarianAuth.UserId,
            DateTime.UtcNow.AddDays(24));

        var response = await assistantClient.PutAsJsonAsync(
            $"/api/Appointments/{Guid.NewGuid()}",
            request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAppointment_CompletedAppointment_ShouldReturnConflict()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var assistantClient = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                assistantClient,
                "update-completed-assistant@example.com");

        OwnerTestHelper.SetBearerToken(
            assistantClient,
            assistantAuth.Token);

        var statusRequest = new UpdateAppointmentStatusRequestDto
        {
            Status = AppointmentStatus.Confirmed
        };

        var confirmResponse = await assistantClient.PatchAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}/status",
            statusRequest);

        Assert.Equal(HttpStatusCode.OK, confirmResponse.StatusCode);

        statusRequest.Status = AppointmentStatus.Completed;

        var completeResponse = await assistantClient.PatchAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}/status",
            statusRequest);

        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);

        var updateRequest = CreateUpdateRequest(
            data.VeterinarianId,
            DateTime.UtcNow.AddDays(25));

        var response = await assistantClient.PutAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}",
            updateRequest);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAppointment_WithInactiveVeterinarian_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        var inactiveVeterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "inactive-update-veterinarian@example.com");

        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var veterinarian = await userManager.FindByIdAsync(
                inactiveVeterinarianAuth.UserId);

            Assert.NotNull(veterinarian);

            veterinarian.IsActive = false;

            var result = await userManager.UpdateAsync(veterinarian);

            Assert.True(
                result.Succeeded,
                string.Join("; ", result.Errors.Select(
                    error => error.Description)));
        }

        using var assistantClient = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                assistantClient,
                "update-inactive-vet-assistant@example.com");

        OwnerTestHelper.SetBearerToken(
            assistantClient,
            assistantAuth.Token);

        var request = CreateUpdateRequest(
            inactiveVeterinarianAuth.UserId,
            DateTime.UtcNow.AddDays(26));

        var response = await assistantClient.PutAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}",
            request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAppointment_WithOverlappingAppointment_ShouldReturnConflict()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var assistantClient = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                assistantClient,
                "update-overlap-assistant@example.com");

        OwnerTestHelper.SetBearerToken(
            assistantClient,
            assistantAuth.Token);

        var secondPetRequest = new CreatePetRequestDto
        {
            OwnerId = data.OwnerId,
            Name = "Bella",
            SpeciesId = DogSpeciesId,
            Gender = PetGender.Unknown,
            BreedId = GetBreedId("Golden Retriever"),
            DateOfBirth = new DateOnly(2022, 4, 10),
            Weight = 28m,
            Color = "Golden",
            MicrochipNumber = $"OVL{Guid.NewGuid():N}"[..15]
        };

        var secondPetResponse = await assistantClient.PostAsJsonAsync(
            "/api/Pets",
            secondPetRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            secondPetResponse.StatusCode);

        var secondPet = await secondPetResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(secondPet);

        var conflictingStartAt = DateTime.UtcNow.AddDays(30);

        var conflictingAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = secondPet.Id,
            VeterinarianId = data.VeterinarianId,
            StartAt = conflictingStartAt,
            EndAt = conflictingStartAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Conflicting appointment"
        };

        var createResponse = await assistantClient.PostAsJsonAsync(
            "/api/Appointments",
            conflictingAppointmentRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var updateRequest = CreateUpdateRequest(
            data.VeterinarianId,
            conflictingStartAt.AddMinutes(15));

        var response = await assistantClient.PutAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}",
            updateRequest);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private static async Task<AppointmentUpdateTestData>
        CreateAppointmentTestDataAsync(
            VetCareWebApplicationFactory factory)
    {
        using var ownerClient = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            ownerClient,
            $"appointment-update-{Guid.NewGuid():N}@example.com");

        OwnerTestHelper.SetBearerToken(
            ownerClient,
            ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Max",
            SpeciesId = DogSpeciesId,
            Gender = PetGender.Unknown,
            BreedId = GetBreedId("Labrador"),
            DateOfBirth = new DateOnly(2021, 5, 10),
            Weight = 25m,
            Color = "Golden",
            MicrochipNumber = $"UPD{Guid.NewGuid():N}"[..15]
        };

        var petResponse = await ownerClient.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content
            .ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                $"update-vet-{Guid.NewGuid():N}@example.com");

        var startAt = DateTime.UtcNow.AddDays(15);

        var appointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Original appointment reason"
        };

        var appointmentResponse = await ownerClient.PostAsJsonAsync(
            "/api/Appointments",
            appointmentRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            appointmentResponse.StatusCode);

        var appointment = await appointmentResponse.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        Assert.NotNull(appointment);

        return new AppointmentUpdateTestData
        {
            OwnerId = ownerAuth.UserId,
            OwnerToken = ownerAuth.Token,
            VeterinarianId = veterinarianAuth.UserId,
            VeterinarianToken = veterinarianAuth.Token,
            AppointmentId = appointment.Id
        };
    }

    private static UpdateAppointmentRequestDto CreateUpdateRequest(
        string veterinarianId,
        DateTime startAt)
    {
        return new UpdateAppointmentRequestDto
        {
            VeterinarianId = veterinarianId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(45),
            AppointmentType = AppointmentType.FollowUp,
            Reason = "Updated appointment reason",
            Notes = "Updated appointment notes"
        };
    }

    private static async Task<AuthResponseDto> LoginAdminAsync(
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

        var auth = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        Assert.NotNull(auth);

        return auth;
    }

    private sealed class AppointmentUpdateTestData
    {
        public string OwnerId { get; init; } = string.Empty;

        public string OwnerToken { get; init; } = string.Empty;

        public string VeterinarianId { get; init; } = string.Empty;

        public string VeterinarianToken { get; init; } = string.Empty;

        public Guid AppointmentId { get; init; }
    }
}
