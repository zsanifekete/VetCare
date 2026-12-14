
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

    public UsersController(IUserService userService)
    {
        _userService = userService;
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
        return Accepted(staff);
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateStaff(string id)
    {
        var deactivated = await _userService.DeactivateStaffAsync(id);
        return deactivated ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDeactivatedStaff(string id)
    {
        var deleted = await _userService.DeleteDeactivatedStaffAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
