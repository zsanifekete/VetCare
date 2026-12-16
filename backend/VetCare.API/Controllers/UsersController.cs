
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Users;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IAdminDataService _adminDataService;

    public UsersController(
        IUserService userService,
        IAdminDataService adminDataService)
    {
        _userService = userService;
        _adminDataService = adminDataService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUserProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var profile = await _userService.GetCurrentUserProfileAsync(userId);

        if (profile is null)
        {
            return NotFound();
        }

        return Ok(profile);
    }

    [HttpGet("veterinarians")]
    [Authorize(Roles = "Admin,Assistant,Veterinarian,PetOwner")]
    public async Task<ActionResult<IReadOnlyList<UserProfileDto>>> GetVeterinarians()
    {
        var veterinarians = await _userService.GetVeterinariansAsync();

        return Ok(veterinarians);
    }

    [HttpGet("staff")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<UserProfileDto>>> GetStaff()
    {
        return Ok(await _userService.GetStaffAsync());
    }

    [HttpPost("staff/invitations")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<StaffInvitationResponseDto>> InviteStaff(
        [FromBody] CreateStaffInvitationRequestDto request)
    {
        var staff = await _userService.InviteStaffAsync(request);
        await RecordAuditAsync("Staff", staff.Staff.Id, "invited");
        return Accepted(staff);
    }

    [HttpPost("staff/{id}/invitation/resend")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<StaffInvitationResponseDto>> ResendStaffInvitation(
        string id)
    {
        var invitation = await _userService.ResendStaffInvitationAsync(id);
        if (invitation is null)
        {
            return NotFound();
        }

        await RecordAuditAsync("Staff", id, "invitation resent");
        return Accepted(invitation);
    }

    [HttpPatch("{id}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStaffRole(
        string id,
        [FromBody] UpdateStaffRoleRequestDto request)
    {
        if (id == User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            return Conflict("A saját szerepköröd nem módosítható.");
        }

        var updated = await _userService.UpdateStaffRoleAsync(id, request.Role);
        if (!updated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Staff", id, "role changed");
        return NoContent();
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateStaff(string id)
    {
        if (id == User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            return Conflict("A saját fiókodat nem deaktiválhatod.");
        }

        var deactivated = await _userService.DeactivateStaffAsync(id);
        if (!deactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Staff", id, "deactivated");
        return NoContent();
    }

    [HttpPatch("{id}/reactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReactivateStaff(string id)
    {
        var reactivated = await _userService.ReactivateStaffAsync(id);
        if (!reactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Staff", id, "reactivated");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDeactivatedStaff(string id)
    {
        var deleted = await _userService.DeleteDeactivatedStaffAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        await RecordAuditAsync("Staff", id, "deleted");
        return NoContent();
    }

    private Task RecordAuditAsync(string entityType, string entityId, string action)
    {
        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException();
        var actorName = string.Join(
            " ",
            User.FindFirstValue(ClaimTypes.GivenName),
            User.FindFirstValue(ClaimTypes.Surname)).Trim();
        return _adminDataService.RecordAuditAsync(
            actorId,
            actorName,
            action,
            entityType,
            entityId);
    }
}
