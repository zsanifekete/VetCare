
using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Appointments;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Appointments;

public class AppointmentCancellationTests
{
    [Fact]
    public async Task CancelAppointment_AsPetOwner_ShouldCancelOwnAppointment()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var client = factory.CreateClient();

        OwnerTestHelper.SetBearerToken(client, data.OwnerToken);

        var response = await client.PatchAsync(
            $"/api/Appointments/{data.AppointmentId}/cancel",
            null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var appointment = await GetAppointmentAsync(
            client,
            data.AppointmentId,
            data.OwnerToken);

        Assert.Equal(AppointmentStatus.Cancelled, appointment.Status);
    }

    [Fact]
    public async Task CancelAppointment_AsAssistant_ShouldCancelAppointment()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var client = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                client,
                $"cancel-assistant-{Guid.NewGuid():N}@example.com");

        OwnerTestHelper.SetBearerToken(client, assistantAuth.Token);

        var response = await client.PatchAsync(
            $"/api/Appointments/{data.AppointmentId}/cancel",
            null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task CancelAppointment_AsPetOwnerWithAnotherOwnersAppointment_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var anotherOwnerClient = factory.CreateClient();

        var anotherOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            anotherOwnerClient,
            $"another-cancel-owner-{Guid.NewGuid():N}@example.com");

        OwnerTestHelper.SetBearerToken(
            anotherOwnerClient,
            anotherOwnerAuth.Token);

        var response = await anotherOwnerClient.PatchAsync(
            $"/api/Appointments/{data.AppointmentId}/cancel",
            null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CancelAppointment_NonExistingAppointment_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();

        using var client = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                client,
                $"cancel-not-found-assistant-{Guid.NewGuid():N}@example.com");

        OwnerTestHelper.SetBearerToken(client, assistantAuth.Token);

        var response = await client.PatchAsync(
            $"/api/Appointments/{Guid.NewGuid()}/cancel",
            null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CancelAppointment_CompletedAppointment_ShouldReturnConflict()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateAppointmentTestDataAsync(factory);

        using var client = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                client,
                $"cancel-completed-assistant-{Guid.NewGuid():N}@example.com");

        OwnerTestHelper.SetBearerToken(client, assistantAuth.Token);

        var statusRequest = new UpdateAppointmentStatusRequestDto
        {
            Status = AppointmentStatus.Confirmed
        };

        var confirmResponse = await client.PatchAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}/status",
            statusRequest);

        Assert.Equal(HttpStatusCode.OK, confirmResponse.StatusCode);

        statusRequest.Status = AppointmentStatus.Completed;

        var completeResponse = await client.PatchAsJsonAsync(
            $"/api/Appointments/{data.AppointmentId}/status",
            statusRequest);

        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);

        var cancelResponse = await client.PatchAsync(
            $"/api/Appointments/{data.AppointmentId}/cancel",
            null);

        Assert.Equal(HttpStatusCode.Conflict, cancelResponse.StatusCode);
    }

    private static async Task<CancellationTestData>
        CreateAppointmentTestDataAsync(
            VetCareWebApplicationFactory factory)
    {
        using var ownerClient = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            ownerClient,
            $"cancel-owner-{Guid.NewGuid():N}@example.com");

        OwnerTestHelper.SetBearerToken(
            ownerClient,
            ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Max",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Labrador",
            DateOfBirth = new DateOnly(2021, 5, 10),
            Weight = 25m,
            Color = "Golden",
            MicrochipNumber = $"CAN{Guid.NewGuid():N}"[..15]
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
                $"cancel-vet-{Guid.NewGuid():N}@example.com");

        var startAt = DateTime.UtcNow.AddDays(40);

        var appointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Appointment for cancellation testing"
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

        return new CancellationTestData
        {
            OwnerToken = ownerAuth.Token,
            AppointmentId = appointment.Id
        };
    }

    private static async Task<AppointmentResponseDto> GetAppointmentAsync(
        HttpClient client,
        Guid appointmentId,
        string ownerToken)
    {
        OwnerTestHelper.SetBearerToken(client, ownerToken);

        var response = await client.GetAsync(
            $"/api/Appointments/{appointmentId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var appointment = await response.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        Assert.NotNull(appointment);

        return appointment;
    }

    private sealed class CancellationTestData
    {
        public string OwnerToken { get; init; } = string.Empty;

        public Guid AppointmentId { get; init; }
    }
}
