using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using VetCare.Application.DTOs.Users;
using VetCare.Tests.Integration.Appointments;
using VetCare.Tests.Integration.Infrastructure;
using VetCare.Tests.Integration.Owners;
using VetCare.Infrastructure.Identity;

namespace VetCare.Tests.Integration.Users;

public class VeterinarianListTests
{
    [Fact]
    public async Task GetVeterinarians_AsPetOwner_ReturnsOnlyActiveVeterinarians()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var activeVeterinarian =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "active-veterinarian@example.com");
        var inactiveVeterinarian =
            await AppointmentTestHelper.RegisterVeterinarianAsync(
                factory,
                "inactive-veterinarian@example.com");

        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByIdAsync(
                inactiveVeterinarian.UserId);

            Assert.NotNull(user);
            user.IsActive = false;
            var result = await userManager.UpdateAsync(user);
            Assert.True(result.Succeeded);
        }

        var owner = await OwnerTestHelper.RegisterOwnerAsync(
            client,
            "veterinarian-list-owner@example.com");
        OwnerTestHelper.SetBearerToken(client, owner.Token);

        var response = await client.GetAsync("/api/Users/veterinarians");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var veterinarians = await response.Content
            .ReadFromJsonAsync<List<UserProfileDto>>();

        Assert.NotNull(veterinarians);
        var veterinarian = Assert.Single(veterinarians);
        Assert.Equal(activeVeterinarian.UserId, veterinarian.Id);
        Assert.Equal("John", veterinarian.FirstName);
        Assert.Equal("Veterinarian", veterinarian.LastName);
        Assert.Contains("Veterinarian", veterinarian.Roles);
        Assert.True(veterinarian.IsActive);
    }

    [Fact]
    public async Task GetVeterinarians_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/Users/veterinarians");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
