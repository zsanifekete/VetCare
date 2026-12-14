using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Appointments;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Appointments;

public class AppointmentCreationTests
{
    [Fact]
    public async Task CreateAppointment_AsPetOwner_ShouldCreateAppointment()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "appointment-owner@example.com");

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
            MicrochipNumber = "123456789012347"
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(factory);

        var appointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = DateTime.UtcNow.AddDays(1),
            EndAt = DateTime.UtcNow.AddDays(1).AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Routine check-up"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            appointmentRequest);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var appointment = await response.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        Assert.NotNull(appointment);
        Assert.Equal(pet.Id, appointment.PetId);
        Assert.Equal(veterinarianAuth.UserId, appointment.VeterinarianId);
        Assert.Equal(AppointmentType.General, appointment.AppointmentType);
        Assert.Equal(AppointmentStatus.Scheduled, appointment.Status);
        Assert.Equal("Routine check-up", appointment.Reason);
        Assert.True(appointment.EndAt > appointment.StartAt);
    }

    [Fact]
    public async Task CreateAppointment_AsPetOwnerWithAnotherOwnersPet_ShouldReturnForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var firstOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "first-appointment-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, firstOwnerAuth.Token);

        using var secondOwnerClient = factory.CreateClient();

        var secondOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            secondOwnerClient,
            "second-appointment-owner@example.com");

        OwnerTestHelper.SetBearerToken(
            secondOwnerClient,
            secondOwnerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Bodri",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Labrador",
            DateOfBirth = new DateOnly(2020, 5, 10),
            Weight = 25.5m,
            Color = "Golden",
            MicrochipNumber = "123456789012348"
        };

        var petResponse = await secondOwnerClient.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(factory);

        var startAt = DateTime.UtcNow.AddDays(1);

        var appointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Routine check-up"
        };

        OwnerTestHelper.SetBearerToken(client, firstOwnerAuth.Token);

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            appointmentRequest);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_WithOverlappingVeterinarianAppointment_ShouldReturnConflict()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "overlap-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Max",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "German Shepherd",
            DateOfBirth = new DateOnly(2021, 3, 15),
            Weight = 30m,
            Color = "Black and tan",
            MicrochipNumber = "123456789012349"
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(factory);

        var startAt = DateTime.UtcNow.AddDays(2);

        var firstAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "First appointment"
        };

        var firstResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            firstAppointmentRequest);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt.AddMinutes(15),
            EndAt = startAt.AddMinutes(45),
            AppointmentType = AppointmentType.FollowUp,
            Reason = "Overlapping appointment"
        };

        var secondResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            secondAppointmentRequest);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_WithAdjacentAppointments_ShouldCreateBothAppointments()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "adjacent-appointments-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Bella",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Golden Retriever",
            DateOfBirth = new DateOnly(2022, 4, 10),
            Weight = 28m,
            Color = "Golden",
            MicrochipNumber = "123456789012350"
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(factory);

        var startAt = DateTime.UtcNow.AddDays(3);

        var firstAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "First appointment"
        };

        var secondAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt.AddMinutes(30),
            EndAt = startAt.AddMinutes(60),
            AppointmentType = AppointmentType.FollowUp,
            Reason = "Second appointment"
        };

        var firstResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            firstAppointmentRequest);

        var secondResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            secondAppointmentRequest);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);

        var firstAppointment = await firstResponse.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        var secondAppointment = await secondResponse.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        Assert.NotNull(firstAppointment);
        Assert.NotNull(secondAppointment);

        Assert.Equal(firstAppointment.EndAt, secondAppointment.StartAt);
    }

    [Fact]
    public async Task CreateAppointment_WithDifferentPetsAndSameVeterinarian_ShouldReturnConflict()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "same-vet-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var firstPetRequest = new CreatePetRequestDto
        {
            Name = "Max",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "German Shepherd",
            DateOfBirth = new DateOnly(2021, 3, 15),
            Weight = 30m,
            Color = "Black and tan",
            MicrochipNumber = "123456789012351"
        };

        var firstPetResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            firstPetRequest);

        Assert.Equal(HttpStatusCode.Created, firstPetResponse.StatusCode);

        var firstPet = await firstPetResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(firstPet);

        var secondPetRequest = new CreatePetRequestDto
        {
            Name = "Bella",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Golden Retriever",
            DateOfBirth = new DateOnly(2022, 4, 10),
            Weight = 28m,
            Color = "Golden",
            MicrochipNumber = "123456789012352"
        };

        var secondPetResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            secondPetRequest);

        Assert.Equal(HttpStatusCode.Created, secondPetResponse.StatusCode);

        var secondPet = await secondPetResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(secondPet);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(factory);

        var startAt = DateTime.UtcNow.AddDays(4);

        var firstAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = firstPet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "First pet appointment"
        };

        var secondAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = secondPet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.FollowUp,
            Reason = "Second pet appointment"
        };

        var firstAppointmentResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            firstAppointmentRequest);

        Assert.Equal(HttpStatusCode.Created, firstAppointmentResponse.StatusCode);

        var secondAppointmentResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            secondAppointmentRequest);

        Assert.Equal(HttpStatusCode.Conflict, secondAppointmentResponse.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_WithSamePetAndDifferentVeterinarians_ShouldReturnConflict()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "same-pet-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Luna",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Border Collie",
            DateOfBirth = new DateOnly(2022, 6, 12),
            Weight = 20m,
            Color = "Black and white",
            MicrochipNumber = "123456789012353"
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var firstVeterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "first-veterinarian@example.com");

        var secondVeterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "second-veterinarian@example.com");

        var startAt = DateTime.UtcNow.AddDays(5);

        var firstAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = firstVeterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "First veterinarian appointment"
        };

        var secondAppointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = secondVeterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.FollowUp,
            Reason = "Second veterinarian appointment"
        };

        var firstAppointmentResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            firstAppointmentRequest);

        Assert.Equal(HttpStatusCode.Created, firstAppointmentResponse.StatusCode);

        var secondAppointmentResponse = await client.PostAsJsonAsync(
            "/api/Appointments",
            secondAppointmentRequest);

        Assert.Equal(HttpStatusCode.Conflict, secondAppointmentResponse.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_WithNonExistingPet_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "non-existing-pet-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "non-existing-pet-veterinarian@example.com");

        var startAt = DateTime.UtcNow.AddDays(6);

        var appointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = Guid.NewGuid(),
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Appointment for a non-existing pet"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            appointmentRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_WithInactivePet_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "inactive-pet-appointment-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Rocky",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Bulldog",
            DateOfBirth = new DateOnly(2021, 8, 20),
            Weight = 24m,
            Color = "Brown",
            MicrochipNumber = "123456789012354"
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var deactivateResponse = await client.DeleteAsync(
            $"/api/Pets/{pet.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deactivateResponse.StatusCode);

        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "inactive-pet-veterinarian@example.com");

        var startAt = DateTime.UtcNow.AddDays(7);

        var appointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = veterinarianAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Appointment for an inactive pet"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            appointmentRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_WithNonExistingVeterinarian_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "non-existing-veterinarian-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Charlie",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Beagle",
            DateOfBirth = new DateOnly(2022, 2, 15),
            Weight = 12m,
            Color = "Brown and white",
            MicrochipNumber = "123456789012355"
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var startAt = DateTime.UtcNow.AddDays(8);

        var appointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = Guid.NewGuid().ToString(),
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Appointment with a non-existing veterinarian"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            appointmentRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateAppointment_WithNonVeterinarianUser_ShouldReturnBadRequest()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "non-veterinarian-owner@example.com");

        OwnerTestHelper.SetBearerToken(client, ownerAuth.Token);

        var petRequest = new CreatePetRequestDto
        {
            Name = "Charlie",
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Beagle",
            DateOfBirth = new DateOnly(2022, 2, 15),
            Weight = 12m,
            Color = "Brown and white",
            MicrochipNumber = "123456789012356"
        };

        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            petRequest);

        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);

        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                client,
                "non-veterinarian-assistant@example.com");

        var startAt = DateTime.UtcNow.AddDays(9);

        var appointmentRequest = new CreateAppointmentRequestDto
        {
            PetId = pet.Id,
            VeterinarianId = assistantAuth.UserId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Appointment with a non-veterinarian"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            appointmentRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}