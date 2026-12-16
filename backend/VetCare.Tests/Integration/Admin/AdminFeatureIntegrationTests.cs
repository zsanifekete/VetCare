using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VetCare.Application.DTOs.Admin;
using VetCare.Application.DTOs.Appointments;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Pets;
using VetCare.Application.DTOs.Species;
using VetCare.Domain.Entities;
using VetCare.Domain.Enums;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;
using VetCare.Tests.Helpers;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Admin;

public class AdminFeatureIntegrationTests
{
    [Fact]
    public async Task AdminCanManageServiceOfferingsAndPublicCatalogShowsOnlyActiveEntries()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var adminClient = factory.CreateClient();
        using var publicClient = factory.CreateClient();
        await AuthenticateAdminAsync(adminClient);

        var createResponse = await adminClient.PostAsJsonAsync(
            "/api/ServiceOfferings",
            new SaveServiceOfferingRequestDto
            {
                Name = "General consultation",
                Description = "Routine veterinary consultation.",
                DurationMinutes = 30,
                Price = 12000
            });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content
            .ReadFromJsonAsync<ServiceOfferingDto>();
        Assert.NotNull(created);
        var publicServices = await publicClient.GetFromJsonAsync<ServiceOfferingDto[]>(
            "/api/ServiceOfferings");
        Assert.NotNull(publicServices);
        Assert.Single(publicServices);

        Assert.Equal(HttpStatusCode.NoContent, (await adminClient.PatchAsync(
            $"/api/ServiceOfferings/{created.Id}/deactivate",
            null)).StatusCode);
        var activeServices = await publicClient.GetFromJsonAsync<ServiceOfferingDto[]>(
            "/api/ServiceOfferings");
        Assert.NotNull(activeServices);
        Assert.Empty(activeServices);
        Assert.Equal(HttpStatusCode.Forbidden, (await publicClient.GetAsync(
            "/api/ServiceOfferings?includeInactive=true")).StatusCode);

        var adminCatalog = await adminClient.GetFromJsonAsync<ServiceOfferingDto[]>(
            "/api/ServiceOfferings?includeInactive=true");
        Assert.Contains(adminCatalog!, item =>
            item.Id == created.Id && !item.IsActive);

        Assert.Equal(HttpStatusCode.NoContent, (await adminClient.PatchAsync(
            $"/api/ServiceOfferings/{created.Id}/reactivate",
            null)).StatusCode);
        var audit = await adminClient.GetFromJsonAsync<AuditLogDto[]>(
            "/api/Admin/audit-logs");
        Assert.Equal(
            new[] { "created", "deactivated", "reactivated" },
            audit!.OrderBy(item => item.Id).Select(item => item.Action));
    }

    [Fact]
    public async Task AdminCanManageClinicSettingsAndReportsDatabaseAggregatesWithoutClinicalData()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthenticateAdminAsync(client);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var settingsResponse = await client.PutAsJsonAsync(
            "/api/Admin/clinic-settings",
            new UpdateClinicSettingsRequestDto
            {
                ClinicName = "VetCare Test Clinic",
                Address = "1 Test Street",
                PhoneNumber = "+3612345678",
                Email = "clinic@example.com",
                Website = "https://clinic.example.com",
                OpeningHours = "Weekdays 09:00-17:00",
                TimeZoneId = "UTC"
            });
        Assert.Equal(HttpStatusCode.OK, settingsResponse.StatusCode);

        var owner = await CreateUserAsync(
            factory,
            "report-owner@example.com",
            "PetOwner");
        var petResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            new CreatePetRequestDto
            {
                OwnerId = owner.Id,
                Name = "Report pet",
                SpeciesId = PetTestData.DogSpeciesId,
                Gender = PetGender.Unknown
            });
        Assert.Equal(HttpStatusCode.Created, petResponse.StatusCode);
        var pet = await petResponse.Content.ReadFromJsonAsync<PetResponseDto>();
        Assert.NotNull(pet);

        var veterinarian = await CreateUserAsync(
            factory,
            "report-vet@example.com",
            "Veterinarian");
        using (var scope = factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();
            var startAt = today.ToDateTime(
                new TimeOnly(10, 0),
                DateTimeKind.Utc);
            context.Appointments.AddRange(
                new Appointment
                {
                    PetId = pet.Id,
                    VeterinarianId = veterinarian.Id,
                    StartAt = startAt,
                    EndAt = startAt.AddMinutes(30),
                    AppointmentType = AppointmentType.General,
                    Status = AppointmentStatus.Scheduled
                },
                new Appointment
                {
                    PetId = pet.Id,
                    VeterinarianId = veterinarian.Id,
                    StartAt = startAt.AddHours(1),
                    EndAt = startAt.AddHours(1).AddMinutes(30),
                    AppointmentType = AppointmentType.FollowUp,
                    Status = AppointmentStatus.Completed
                });
            await context.SaveChangesAsync();
        }

        var savedSettings = await client.GetFromJsonAsync<ClinicSettingsDto>(
            "/api/Admin/clinic-settings");
        Assert.NotNull(savedSettings);
        Assert.Equal("VetCare Test Clinic", savedSettings.ClinicName);
        Assert.Equal("UTC", savedSettings.TimeZoneId);

        var reportResponse = await client.GetAsync(
            $"/api/Admin/reports?fromDate={today:yyyy-MM-dd}&toDate={today:yyyy-MM-dd}");
        Assert.Equal(HttpStatusCode.OK, reportResponse.StatusCode);
        var reportJson = await reportResponse.Content.ReadAsStringAsync();
        var report = JsonSerializer.Deserialize<AdminReportResponseDto>(
            reportJson,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.NotNull(report);
        Assert.Equal(1, report.NewOwners);
        Assert.Equal(1, report.NewPets);
        Assert.Equal(2, report.Appointments);
        Assert.Equal(1, report.ScheduledAppointments);
        Assert.Equal(1, report.CompletedAppointments);
        var defaultReport = await client.GetFromJsonAsync<AdminReportResponseDto>(
            "/api/Admin/reports");
        Assert.NotNull(defaultReport);
        Assert.Equal(today.AddDays(-29), defaultReport.FromDate);
        Assert.Equal(today, defaultReport.ToDate);
        using var reportDocument = JsonDocument.Parse(reportJson);
        Assert.False(reportDocument.RootElement.TryGetProperty(
            "recentExaminations",
            out _));
        Assert.False(reportDocument.RootElement.TryGetProperty(
            "totalExaminations",
            out _));
    }

    [Fact]
    public async Task AdminCanReactivateCatalogEntriesAndManagePetsWithoutAuditingReads()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthenticateAdminAsync(client);

        var speciesResponse = await client.PostAsJsonAsync(
            "/api/Species",
            new CreateSpeciesRequestDto { Name = "Test species" });
        Assert.Equal(HttpStatusCode.Created, speciesResponse.StatusCode);
        var species = await speciesResponse.Content
            .ReadFromJsonAsync<SpeciesResponseDto>();
        Assert.NotNull(species);
        var breedResponse = await client.PostAsJsonAsync(
            "/api/Breeds",
            new CreateBreedRequestDto
            {
                SpeciesId = species.Id,
                Name = "Test breed"
            });
        Assert.Equal(HttpStatusCode.Created, breedResponse.StatusCode);
        var breed = await breedResponse.Content.ReadFromJsonAsync<BreedResponseDto>();
        Assert.NotNull(breed);

        Assert.Equal(HttpStatusCode.NoContent, (await client.PatchAsync(
            $"/api/Breeds/{breed.Id}/deactivate",
            null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PatchAsync(
            $"/api/Species/{species.Id}/deactivate",
            null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PatchAsync(
            $"/api/Species/{species.Id}/reactivate",
            null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PatchAsync(
            $"/api/Breeds/{breed.Id}/reactivate",
            null)).StatusCode);

        var owner = await CreateUserAsync(
            factory,
            "pet-admin-owner@example.com",
            "PetOwner");
        var createPetResponse = await client.PostAsJsonAsync(
            "/api/Pets",
            new CreatePetRequestDto
            {
                OwnerId = owner.Id,
                Name = "Managed pet",
                SpeciesId = PetTestData.DogSpeciesId,
                Gender = PetGender.Unknown
            });
        Assert.Equal(HttpStatusCode.Created, createPetResponse.StatusCode);
        var pet = await createPetResponse.Content.ReadFromJsonAsync<PetResponseDto>();
        Assert.NotNull(pet);

        var auditAfterCreate = await client.GetFromJsonAsync<AuditLogDto[]>(
            "/api/Admin/audit-logs");
        Assert.NotNull(auditAfterCreate);
        var auditCountAfterCreate = auditAfterCreate.Length;
        var detailsResponse = await client.GetAsync($"/api/Pets/{pet.Id}");
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);
        using (var petJson = JsonDocument.Parse(
            await detailsResponse.Content.ReadAsStringAsync()))
        {
            Assert.False(petJson.RootElement.TryGetProperty("examinations", out _));
            Assert.False(petJson.RootElement.TryGetProperty("vaccinations", out _));
        }

        var auditAfterRead = await client.GetFromJsonAsync<AuditLogDto[]>(
            "/api/Admin/audit-logs");
        Assert.Equal(auditCountAfterCreate, auditAfterRead!.Length);

        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync(
            $"/api/Pets/{pet.Id}",
            new UpdatePetRequestDto
            {
                Name = "Updated managed pet",
                SpeciesId = PetTestData.DogSpeciesId,
                Gender = PetGender.Unknown
            })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(
            $"/api/Pets/{pet.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PatchAsync(
            $"/api/Pets/{pet.Id}/reactivate",
            null)).StatusCode);

        var activePets = await client.GetFromJsonAsync<PetResponseDto[]>(
            "/api/Pets");
        Assert.Contains(activePets!, item =>
            item.Id == pet.Id &&
            item.Name == "Updated managed pet" &&
            item.IsActive);
        var finalAudit = await client.GetFromJsonAsync<AuditLogDto[]>(
            "/api/Admin/audit-logs");
        Assert.Equal(auditCountAfterCreate + 3, finalAudit!.Length);
    }

    [Fact]
    public async Task AuditLogEntriesCannotBeModifiedOrDeleted()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthenticateAdminAsync(client);
        var createResponse = await client.PostAsJsonAsync(
            "/api/ServiceOfferings",
            new SaveServiceOfferingRequestDto
            {
                Name = "Audited service",
                Description = "Used to seed an audit entry.",
                DurationMinutes = 20,
                Price = 5000
            });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();
        var entry = await context.AuditLogEntries.FirstAsync();
        entry.Action = "tampered";
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => context.SaveChangesAsync());

        context.Entry(entry).State = EntityState.Detached;
        var deleteEntry = await context.AuditLogEntries.FirstAsync();
        context.AuditLogEntries.Remove(deleteEntry);
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => context.SaveChangesAsync());
    }

    private static async Task AuthenticateAdminAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/Auth/login",
            new LoginRequestDto
            {
                Email = "admin@vetcare.test",
                Password = "TestAdmin123!"
            });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var admin = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(admin);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", admin.Token);
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        VetCareWebApplicationFactory factory,
        string email,
        string role)
    {
        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "Test",
            LastName = role
        };
        var createResult = await userManager.CreateAsync(user, "TestUser123!");
        Assert.True(createResult.Succeeded, string.Join(
            ", ",
            createResult.Errors.Select(error => error.Description)));
        var roleResult = await userManager.AddToRoleAsync(user, role);
        Assert.True(roleResult.Succeeded, string.Join(
            ", ",
            roleResult.Errors.Select(error => error.Description)));
        return user;
    }
}
