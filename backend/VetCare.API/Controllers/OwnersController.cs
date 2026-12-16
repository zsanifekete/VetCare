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
    private readonly IAdminDataService _adminDataService;

    public OwnersController(
        IOwnerService ownerService,
        IAdminDataService adminDataService)
    {
        _ownerService = ownerService;
        _adminDataService = adminDataService;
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
        if (User.IsInRole("Admin"))
        {
            await RecordAuditAsync("Owner", owner.Id, "invited");
        }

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

        if (User.IsInRole("Admin"))
        {
            await RecordAuditAsync("Owner", id, "updated");
        }

        return Ok(owner);
    }

    [HttpPatch("{id}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateOwner(string id)
    {
        if (id == User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            return Conflict("A saját fiókodat nem deaktiválhatod.");
        }

        var deactivated = await _ownerService.DeactivateOwnerAsync(id);

        if (!deactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Owner", id, "deactivated");
        return NoContent();
    }

    [HttpPatch("{id}/reactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReactivateOwner(string id)
    {
        var reactivated = await _ownerService.ReactivateOwnerAsync(id);
        if (!reactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Owner", id, "reactivated");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDeactivatedOwner(string id)
    {
        if (id == User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            return Conflict("A saját fiókodat nem törölheted.");
        }

        var deleted = await _ownerService.DeleteDeactivatedOwnerAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        await RecordAuditAsync("Owner", id, "deleted");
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
