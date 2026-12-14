using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Appointments;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Appointments;

public class AdminAppointmentCreationAuthorizationTests
{
    [Fact]
    public async Task CreateAppointment_AsAdmin_ReturnsForbidden()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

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

        var response = await client.PostAsJsonAsync(
            "/api/Appointments",
            new CreateAppointmentRequestDto());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
