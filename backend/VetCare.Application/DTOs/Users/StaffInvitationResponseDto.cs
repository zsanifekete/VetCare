namespace VetCare.Application.DTOs.Users;

public class StaffInvitationResponseDto
{
    public UserProfileDto Staff { get; set; } = new();

    public string? InvitationUrl { get; set; }
}
