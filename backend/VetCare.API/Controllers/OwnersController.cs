using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Owners;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly IOwnerService _ownerService;

    public OwnersController(IOwnerService ownerService)
    {
        _ownerService = ownerService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Assistant")]
    public async Task<ActionResult<IReadOnlyList<OwnerListItemDto>>> GetOwners()
    {
        var owners = await _ownerService.GetOwnersAsync();

        return Ok(owners);
    }

    [HttpPost("invitations")]
    [Authorize(Roles = "Admin,Assistant")]
    public async Task<ActionResult<OwnerResponseDto>> InviteOwner(
        [FromBody] InviteOwnerRequestDto request)
    {
        var owner = await _ownerService.InviteOwnerAsync(request);
        return Accepted(owner);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Assistant,Veterinarian")]
    public async Task<ActionResult<OwnerResponseDto>> GetOwnerById(string id)
    {
        var owner = await _ownerService.GetOwnerByIdAsync(id);

        if (owner is null)
        {
            return NotFound();
        }

        return Ok(owner);
    }

    [HttpGet("me")]
    [Authorize(Roles = "PetOwner")]
    public async Task<ActionResult<OwnerResponseDto>> GetMyProfile()
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (ownerId is null)
        {
            return Unauthorized();
        }

        var owner = await _ownerService.GetMyProfileAsync(ownerId);

        if (owner is null)
        {
            return NotFound();
        }

        return Ok(owner);
    }

    [HttpPut("me")]
    [Authorize(Roles = "PetOwner")]
    public async Task<ActionResult<OwnerResponseDto>> UpdateMyProfile(
        UpdateOwnerRequestDto request)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (ownerId is null)
        {
            return Unauthorized();
        }

        var owner = await _ownerService.UpdateOwnerAsync(ownerId, request);

        if (owner is null)
        {
            return NotFound();
        }

        return Ok(owner);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Assistant")]
    public async Task<ActionResult<OwnerResponseDto>> UpdateOwner(
        string id,
        UpdateOwnerRequestDto request)
    {
        var owner = await _ownerService.UpdateOwnerAsync(id, request);

        if (owner is null)
        {
            return NotFound();
        }

        return Ok(owner);
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateOwner(string id)
    {
        var deactivated = await _ownerService.DeactivateOwnerAsync(id);

        if (!deactivated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDeactivatedOwner(string id)
    {
        var deleted = await _ownerService.DeleteDeactivatedOwnerAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
