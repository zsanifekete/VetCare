using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using VetCare.Application.DTOs.Dashboard;
using VetCare.Domain.Entities;
using VetCare.Domain.Enums;
using VetCare.Infrastructure.Persistence;
using VetCare.Tests.Integration.Appointments;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;

namespace VetCare.Tests.Integration.Dashboard;

public class DashboardApiTests
{
    [Fact]
    public async Task GetDashboard_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/Dashboard");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDashboard_ShouldReturnRoleScopedMetricsAndRecentItems()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var ownerClient = factory.CreateClient();
        using var otherOwnerClient = factory.CreateClient();
        using var assistantClient = factory.CreateClient();

        var ownerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            ownerClient,
            "dashboard-owner@example.com");
        var otherOwnerAuth = await OwnerTestHelper.RegisterOwnerAsync(
            otherOwnerClient,
            "dashboard-other-owner@example.com");
        var veterinarianAuth =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "dashboard-veterinarian@example.com");

        await SeedDashboardDataAsync(
            factory,
            ownerAuth.UserId,
            otherOwnerAuth.UserId,
            veterinarianAuth.UserId);

        var assistantAuth =
            await AppointmentTestHelper.RegisterAssistantAsync(
                assistantClient,
                "dashboard-assistant@example.com");

        OwnerTestHelper.SetBearerToken(ownerClient, ownerAuth.Token);
        OwnerTestHelper.SetBearerToken(assistantClient, assistantAuth.Token);

        var ownerResponse = await ownerClient.GetAsync("/api/Dashboard");
        var assistantResponse = await assistantClient.GetAsync("/api/Dashboard");

        Assert.Equal(HttpStatusCode.OK, ownerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, assistantResponse.StatusCode);

        var ownerDashboard = await ownerResponse.Content
            .ReadFromJsonAsync<DashboardResponseDto>();
        var assistantDashboard = await assistantResponse.Content
            .ReadFromJsonAsync<DashboardResponseDto>();

        Assert.NotNull(ownerDashboard);
        Assert.NotNull(assistantDashboard);

        Assert.Equal(0, ownerDashboard.ActiveOwners);
        Assert.Equal(1, ownerDashboard.ActivePets);
        Assert.Equal(1, ownerDashboard.TodayAppointments);
        Assert.Equal(6, ownerDashboard.UpcomingAppointments);
        Assert.Equal(6, ownerDashboard.TotalExaminations);
        Assert.Equal(5, ownerDashboard.UpcomingAppointmentsList.Count);
        Assert.Equal(5, ownerDashboard.RecentExaminations.Count);
        Assert.All(
            ownerDashboard.UpcomingAppointmentsList,
            appointment => Assert.Equal("Bodri", appointment.PetName));
        Assert.All(
            ownerDashboard.RecentExaminations,
            examination => Assert.Equal("Bodri", examination.PetName));
        Assert.Equal(
            ownerDashboard.UpcomingAppointmentsList
                .OrderBy(appointment => appointment.StartAt)
                .Select(appointment => appointment.Id),
            ownerDashboard.UpcomingAppointmentsList
                .Select(appointment => appointment.Id));
        Assert.Equal("John Doe", ownerDashboard.UpcomingAppointmentsList[0].OwnerName);
        Assert.Equal(
            "John Veterinarian",
            ownerDashboard.UpcomingAppointmentsList[0].VeterinarianName);

        Assert.Equal(2, assistantDashboard.ActiveOwners);
        Assert.Equal(2, assistantDashboard.ActivePets);
        Assert.Equal(2, assistantDashboard.TodayAppointments);
        Assert.Equal(7, assistantDashboard.UpcomingAppointments);
        Assert.Equal(7, assistantDashboard.TotalExaminations);
        Assert.Equal(5, assistantDashboard.UpcomingAppointmentsList.Count);
        Assert.Equal(5, assistantDashboard.RecentExaminations.Count);
        Assert.Equal(
            assistantDashboard.UpcomingAppointmentsList
                .OrderBy(appointment => appointment.StartAt)
                .Select(appointment => appointment.Id),
            assistantDashboard.UpcomingAppointmentsList
                .Select(appointment => appointment.Id));
        Assert.Equal(
            assistantDashboard.RecentExaminations
                .OrderByDescending(examination => examination.ExaminationDate)
                .Select(examination => examination.Id),
            assistantDashboard.RecentExaminations
                .Select(examination => examination.Id));
    }

    private static async Task SeedDashboardDataAsync(
        VetCareWebApplicationFactory factory,
        string ownerId,
        string otherOwnerId,
        string veterinarianId)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var ownerPet = new Pet
        {
            OwnerId = ownerId,
            Name = "Bodri",
            SpeciesId = DogSpeciesId
        };
        var otherOwnerPet = new Pet
        {
            OwnerId = otherOwnerId,
            Name = "Luna",
            SpeciesId = DogSpeciesId
        };

        context.Pets.AddRange(ownerPet, otherOwnerPet);
        await context.SaveChangesAsync();

        var now = DateTime.UtcNow;
        var appointments = Enumerable.Range(1, 6)
            .Select(hour => new Appointment
            {
                PetId = ownerPet.Id,
                VeterinarianId = veterinarianId,
                StartAt = now.Date.AddDays(1).AddHours(hour),
                EndAt = now.Date.AddDays(1).AddHours(hour).AddMinutes(30),
                AppointmentType = AppointmentType.General,
                Status = AppointmentStatus.Scheduled,
                Reason = $"Upcoming appointment {hour}"
            })
            .ToList();

        appointments.Add(new Appointment
        {
            PetId = ownerPet.Id,
            VeterinarianId = veterinarianId,
            StartAt = now.Date.AddHours(1),
            EndAt = now.Date.AddHours(1).AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Status = AppointmentStatus.Cancelled
        });
        appointments.Add(new Appointment
        {
            PetId = ownerPet.Id,
            VeterinarianId = veterinarianId,
            StartAt = now.Date.AddDays(-1).AddHours(12),
            EndAt = now.Date.AddDays(-1).AddHours(12).AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Status = AppointmentStatus.Scheduled
        });
        appointments.Add(new Appointment
        {
            PetId = otherOwnerPet.Id,
            VeterinarianId = veterinarianId,
            StartAt = now.Date.AddDays(2),
            EndAt = now.Date.AddDays(2).AddMinutes(30),
            AppointmentType = AppointmentType.FollowUp,
            Status = AppointmentStatus.Confirmed,
            Reason = "Other owner's appointment"
        });
        appointments.Add(new Appointment
        {
            PetId = otherOwnerPet.Id,
            VeterinarianId = veterinarianId,
            StartAt = now.Date.AddHours(2),
            EndAt = now.Date.AddHours(2).AddMinutes(30),
            AppointmentType = AppointmentType.General,
            Status = AppointmentStatus.Cancelled
        });

        context.Appointments.AddRange(appointments);
        context.Examinations.AddRange(
            Enumerable.Range(0, 6).Select(minutes => new Examination
            {
                PetId = ownerPet.Id,
                VeterinarianId = veterinarianId,
                ExaminationDate = now.AddMinutes(-minutes),
                ExaminationType = ExaminationType.General,
                Diagnosis = $"Owner diagnosis {minutes}"
            }));
        context.Examinations.Add(new Examination
        {
            PetId = otherOwnerPet.Id,
            VeterinarianId = veterinarianId,
            ExaminationDate = now.AddHours(-1),
            ExaminationType = ExaminationType.General,
            Diagnosis = "Other owner's diagnosis"
        });

        await context.SaveChangesAsync();
    }
}
