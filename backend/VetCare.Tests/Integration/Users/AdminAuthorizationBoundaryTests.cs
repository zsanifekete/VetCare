using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using VetCare.Application.DTOs.Appointments;
using VetCare.Application.DTOs.Authentication;
using VetCare.Infrastructure.Identity;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Users;

public class AdminAuthorizationBoundaryTests
{
    [Fact]
    public async Task AdminCanReadAppointmentsButCannotChangeThemOrReadMedicalData()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthenticateAdminAsync(client);
        var id = Guid.NewGuid();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/Appointments")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/Appointments/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync(
            "/api/Appointments",
            new CreateAppointmentRequestDto())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PutAsJsonAsync(
            $"/api/Appointments/{id}",
            new UpdateAppointmentRequestDto())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PatchAsync(
            $"/api/Appointments/{id}/cancel",
            null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PatchAsJsonAsync(
            $"/api/Appointments/{id}/status",
            new UpdateAppointmentStatusRequestDto())).StatusCode);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(
            $"/api/MedicalRecords/pets/{id}/timeline")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(
            $"/api/MedicalRecords/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(
            "/api/Examinations")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(
            $"/api/Examinations/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(
            "/api/Vaccinations")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(
            $"/api/Vaccinations/{id}")).StatusCode);

        var dashboardResponse = await client.GetAsync("/api/Dashboard");
        Assert.Equal(HttpStatusCode.OK, dashboardResponse.StatusCode);
        var dashboardJson = await dashboardResponse.Content.ReadAsStringAsync();
        using var dashboard = JsonDocument.Parse(dashboardJson);
        Assert.False(dashboard.RootElement.TryGetProperty("totalExaminations", out _));
        Assert.False(dashboard.RootElement.TryGetProperty("recentExaminations", out _));
    }

    [Fact]
    public async Task DeactivatedUsersCannotContinueUsingPreviouslyIssuedTokens()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthenticateAdminAsync(client);

        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await userManager.FindByEmailAsync("admin@vetcare.test");
            Assert.NotNull(admin);
            admin.IsActive = false;
            var result = await userManager.UpdateAsync(admin);
            Assert.True(result.Succeeded);
        }

        var response = await client.GetAsync("/api/Dashboard");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AdminCannotAccessClinicalDataOrWriteAppointmentsWithAdditionalClinicalRole()
    {
        using var factory = new VetCareWebApplicationFactory();
        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await userManager.FindByEmailAsync("admin@vetcare.test");
            Assert.NotNull(admin);
            var roleResult = await userManager.AddToRoleAsync(admin, "Veterinarian");
            Assert.True(roleResult.Succeeded);
        }

        using var client = factory.CreateClient();
        await AuthenticateAdminAsync(client);
        var id = Guid.NewGuid();

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(
            $"/api/MedicalRecords/pets/{id}/timeline")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(
            "/api/Examinations")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PatchAsJsonAsync(
            $"/api/Appointments/{id}/status",
            new UpdateAppointmentStatusRequestDto())).StatusCode);
    }

    private static async Task AuthenticateAdminAsync(HttpClient client)
    {
        var loginResponse = await client.PostAsJsonAsync(
            "/api/Auth/login",
            new LoginRequestDto
            {
                Email = "admin@vetcare.test",
                Password = "TestAdmin123!"
            });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var admin = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(admin);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", admin.Token);
    }
}
