using System.Net;
using System.Net.Http.Json;
using System.Web;
using VetCare.Application.DTOs.Authentication;
using VetCare.Application.DTOs.Users;
using VetCare.Tests.Integration.Infrastructure;

namespace VetCare.Tests.Integration.Users;

public class StaffInvitationTests
{
    [Fact]
    public async Task AdminCanInviteStaffAndInviteeCanActivateAccount()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();

        var adminLogin = await client.PostAsJsonAsync(
            "/api/Auth/login",
            new LoginRequestDto
            {
                Email = "admin@vetcare.test",
                Password = "TestAdmin123!"
            });

        Assert.Equal(HttpStatusCode.OK, adminLogin.StatusCode);
        var admin = await adminLogin.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(admin);
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                admin.Token);

        const string invitedEmail = "invited-veterinarian@example.com";
        var invitationResponse = await client.PostAsJsonAsync(
            "/api/Users/staff/invitations",
            new CreateStaffInvitationRequestDto
            {
                FirstName = "Mira",
                LastName = "Doctor",
                Email = invitedEmail,
                Role = "Veterinarian"
            });

        Assert.Equal(HttpStatusCode.Accepted, invitationResponse.StatusCode);
        var invitation = await invitationResponse.Content
            .ReadFromJsonAsync<StaffInvitationResponseDto>();

        Assert.NotNull(invitation);
        Assert.Equal(invitedEmail, invitation.Staff.Email);
        Assert.Contains("Veterinarian", invitation.Staff.Roles);
        Assert.False(invitation.Staff.EmailConfirmed);
        Assert.NotNull(invitation.InvitationUrl);

        var invitationQuery = HttpUtility.ParseQueryString(
            new Uri(invitation.InvitationUrl).Query);
        var activationResponse = await client.PostAsJsonAsync(
            "/api/Auth/complete-invitation",
            new CompleteInvitationRequestDto
            {
                Email = invitationQuery["email"]!,
                Token = invitationQuery["token"]!,
                Password = "StaffPassword123!",
                ConfirmPassword = "StaffPassword123!"
            });

        Assert.Equal(HttpStatusCode.OK, activationResponse.StatusCode);

        var staffLogin = await client.PostAsJsonAsync(
            "/api/Auth/login",
            new LoginRequestDto
            {
                Email = invitedEmail,
                Password = "StaffPassword123!"
            });

        Assert.Equal(HttpStatusCode.OK, staffLogin.StatusCode);
        var staffAuth = await staffLogin.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(staffAuth);
        Assert.Contains("Veterinarian", staffAuth.Roles);
    }
}
