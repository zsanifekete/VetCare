
using System.Net;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Appointments;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Pets;
using VetCare.Domain.Enums;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Appointments;

public class AppointmentQueryTests
{
    [Fact]
    public async Task GetAppointments_AsAdmin_ShouldReturnAllAppointments()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateTestDataAsync(factory);
        using var client = factory.CreateClient();

        var adminAuth = await LoginAdminAsync(client);
        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var response = await client.GetAsync("/api/Appointments");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var appointments = await response.Content
            .ReadFromJsonAsync<List<AppointmentResponseDto>>();

        Assert.NotNull(appointments);
        Assert.Equal(2, appointments.Count);
        Assert.Contains(appointments, a => a.Id == data.FirstAppointmentId);
        Assert.Contains(appointments, a => a.Id == data.SecondAppointmentId);
    }

    [Fact]
    public async Task GetAppointments_AsAssistant_ShouldReturnAllAppointments()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateTestDataAsync(factory);
        using var client = factory.CreateClient();

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                client,
                "query-assistant@example.com");

        OwnerTestHelper.SetBearerToken(client, assistantAuth.Token);

        var response = await client.GetAsync("/api/Appointments");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var appointments = await response.Content
            .ReadFromJsonAsync<List<AppointmentResponseDto>>();

        Assert.NotNull(appointments);
        Assert.Equal(2, appointments.Count);
        Assert.Contains(appointments, a => a.Id == data.FirstAppointmentId);
        Assert.Contains(appointments, a => a.Id == data.SecondAppointmentId);
    }

    [Fact]
    public async Task GetAppointments_AsVeterinarian_ShouldReturnOnlyOwnAppointments()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateTestDataAsync(factory);
        using var client = factory.CreateClient();

        OwnerTestHelper.SetBearerToken(
            client,
            data.FirstVeterinarianToken);

        var response = await client.GetAsync("/api/Appointments");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var appointments = await response.Content
            .ReadFromJsonAsync<List<AppointmentResponseDto>>();

        Assert.NotNull(appointments);
        var appointment = Assert.Single(appointments);

        Assert.Equal(data.FirstAppointmentId, appointment.Id);
        Assert.Equal(
            data.FirstVeterinarianId,
            appointment.VeterinarianId);
    }

    [Fact]
    public async Task GetAppointments_AsPetOwner_ShouldReturnOnlyOwnPetsAppointments()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateTestDataAsync(factory);
        using var client = factory.CreateClient();

        OwnerTestHelper.SetBearerToken(
            client,
            data.FirstOwnerToken);

        var response = await client.GetAsync("/api/Appointments");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var appointments = await response.Content
            .ReadFromJsonAsync<List<AppointmentResponseDto>>();

        Assert.NotNull(appointments);
        var appointment = Assert.Single(appointments);

        Assert.Equal(data.FirstAppointmentId, appointment.Id);
        Assert.Equal(data.FirstPetId, appointment.PetId);
    }

    [Fact]
    public async Task GetAppointmentById_AsPetOwnerWithOwnAppointment_ShouldReturnAppointment()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateTestDataAsync(factory);
        using var client = factory.CreateClient();

        OwnerTestHelper.SetBearerToken(
            client,
            data.FirstOwnerToken);

        var response = await client.GetAsync(
            $"/api/Appointments/{data.FirstAppointmentId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var appointment = await response.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        Assert.NotNull(appointment);
        Assert.Equal(data.FirstAppointmentId, appointment.Id);
        Assert.Equal(data.FirstPetId, appointment.PetId);
    }

    [Fact]
    public async Task GetAppointmentById_AsPetOwnerWithAnotherOwnersAppointment_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();

        var data = await CreateTestDataAsync(factory);
        using var client = factory.CreateClient();

        OwnerTestHelper.SetBearerToken(
            client,
            data.FirstOwnerToken);

        var response = await client.GetAsync(
            $"/api/Appointments/{data.SecondAppointmentId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAppointmentById_NonExistingAppointment_ShouldReturnNotFound()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var adminAuth = await LoginAdminAsync(client);
        OwnerTestHelper.SetBearerToken(client, adminAuth.Token);

        var response = await client.GetAsync(
            $"/api/Appointments/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<AppointmentTestData> CreateTestDataAsync(
        VetCareWebApplicationFactory factory)
    {
        using var firstOwnerClient = factory.CreateClient();

        var firstOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            firstOwnerClient,
            "query-first-owner@example.com");

        OwnerTestHelper.SetBearerToken(
            firstOwnerClient,
            firstOwnerAuth.Token);

        var firstPet = await CreatePetAsync(
            firstOwnerClient,
            "Max",
            "123456789012361");

        using var secondOwnerClient = factory.CreateClient();

        var secondOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            secondOwnerClient,
            "query-second-owner@example.com");

        OwnerTestHelper.SetBearerToken(
            secondOwnerClient,
            secondOwnerAuth.Token);

        var secondPet = await CreatePetAsync(
            secondOwnerClient,
            "Bella",
            "123456789012362");

        var firstVeterinarian =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "query-first-veterinarian@example.com");

        var secondVeterinarian =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "query-second-veterinarian@example.com");

        var firstAppointment = await CreateAppointmentAsync(
            firstOwnerClient,
            firstPet.Id,
            firstVeterinarian.UserId,
            DateTime.UtcNow.AddDays(10));

        var secondAppointment = await CreateAppointmentAsync(
            secondOwnerClient,
            secondPet.Id,
            secondVeterinarian.UserId,
            DateTime.UtcNow.AddDays(11));

        return new AppointmentTestData
        {
            FirstOwnerToken = firstOwnerAuth.Token,
            FirstPetId = firstPet.Id,
            FirstVeterinarianId = firstVeterinarian.UserId,
            FirstVeterinarianToken = firstVeterinarian.Token,
            FirstAppointmentId = firstAppointment.Id,
            SecondAppointmentId = secondAppointment.Id
        };
    }

    private static async Task<PetResponseDto> CreatePetAsync(
        HttpClient client,
        string name,
        string microchipNumber)
    {
        var request = new CreatePetRequestDto
        {
            Name = name,
            Species = Enum.GetValues<PetSpecies>().First(),
            Gender = PetGender.Unknown,
            Breed = "Mixed breed",
            DateOfBirth = new DateOnly(2021, 5, 10),
            Weight = 15m,
            Color = "Brown",
            MicrochipNumber = microchipNumber
        };

        var response = await client.PostAsJsonAsync(
            "/api/Pets",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var pet = await response.Content.ReadFromJsonAsync<PetResponseDto>();

        Assert.NotNull(pet);

        return pet;
    }

    private static async Task<AppointmentResponseDto> CreateAppointmentAsync(
        HttpClient client,
        Guid petId,
        string veterinarianId,
        DateTime startAt)
    {
        var request = new CreateAppointmentRequestDto
        {
            PetId = petId,
            VeterinarianId = veterinarianId,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Reason = "Integration test appointment"
        };

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var appointment = await response.Content
            .ReadFromJsonAsync<AppointmentResponseDto>();

        Assert.NotNull(appointment);

        return appointment;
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

    private sealed class AppointmentTestData
    {
        public string FirstOwnerToken { get; init; } = string.Empty;

        public Guid FirstPetId { get; init; }

        public string FirstVeterinarianId { get; init; } = string.Empty;

        public string FirstVeterinarianToken { get; init; } = string.Empty;

        public Guid FirstAppointmentId { get; init; }

        public Guid SecondAppointmentId { get; init; }
    }
}
