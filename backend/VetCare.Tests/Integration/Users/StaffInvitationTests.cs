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
    public async Task AdminCanResendInvitationChangeRoleAndReactivateStaff()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();
        var admin = await LoginAsAdminAsync(client);
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", admin.Token);

        var inviteResponse = await client.PostAsJsonAsync(
            "/api/Users/staff/invitations",
            new CreateStaffInvitationRequestDto
            {
                FirstName = "Mira",
                LastName = "Assistant",
                Email = "staff-management@example.com",
                Role = "Assistant"
            });
        Assert.Equal(HttpStatusCode.Accepted, inviteResponse.StatusCode);
        var invitation = await inviteResponse.Content
            .ReadFromJsonAsync<StaffInvitationResponseDto>();
        Assert.NotNull(invitation);

        var resendResponse = await client.PostAsync(
            $"/api/Users/staff/{invitation.Staff.Id}/invitation/resend",
            null);
        Assert.Equal(HttpStatusCode.Accepted, resendResponse.StatusCode);

        var roleResponse = await client.PatchAsJsonAsync(
            $"/api/Users/{invitation.Staff.Id}/role",
            new UpdateStaffRoleRequestDto { Role = "Veterinarian" });
        Assert.Equal(HttpStatusCode.NoContent, roleResponse.StatusCode);

        var deactivateResponse = await client.PatchAsync(
            $"/api/Users/{invitation.Staff.Id}/deactivate",
            null);
        Assert.Equal(HttpStatusCode.NoContent, deactivateResponse.StatusCode);

        var reactivateResponse = await client.PatchAsync(
            $"/api/Users/{invitation.Staff.Id}/reactivate",
            null);
        Assert.Equal(HttpStatusCode.NoContent, reactivateResponse.StatusCode);

        var staff = await client.GetFromJsonAsync<UserProfileDto[]>("/api/Users/staff");
        var managedStaff = Assert.Single(staff!, user => user.Id == invitation.Staff.Id);
        Assert.True(managedStaff.IsActive);
        Assert.Contains("Veterinarian", managedStaff.Roles);
        Assert.DoesNotContain("Assistant", managedStaff.Roles);
    }

    [Fact]
    public async Task AdminCannotChangeOrDeactivateTheirOwnAccount()
    {
        using var factory = new VetCareWebApplicationFactory();
        using var client = factory.CreateClient();
        var admin = await LoginAsAdminAsync(client);
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", admin.Token);

        var roleResponse = await client.PatchAsJsonAsync(
            $"/api/Users/{admin.UserId}/role",
            new UpdateStaffRoleRequestDto { Role = "Veterinarian" });
        var deactivateResponse = await client.PatchAsync(
            $"/api/Users/{admin.UserId}/deactivate",
            null);

        Assert.Equal(HttpStatusCode.Conflict, roleResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, deactivateResponse.StatusCode);
    }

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

    private static async Task<AuthResponseDto> LoginAsAdminAsync(HttpClient client)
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
        return admin;
    }
}
