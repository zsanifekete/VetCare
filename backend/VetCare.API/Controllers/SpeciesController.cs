
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Species;
using VetCare.Application.Interfaces;
using System.Security.Claims;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpeciesController : ControllerBase
{
    private readonly ISpeciesService _speciesService;
    private readonly IAdminDataService _adminDataService;

    public SpeciesController(
        ISpeciesService speciesService,
        IAdminDataService adminDataService)
    {
        _speciesService = speciesService;
        _adminDataService = adminDataService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<IReadOnlyList<SpeciesResponseDto>>> GetSpecies(
        [FromQuery] bool includeInactive = false)
    {
        if (includeInactive && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var species = await _speciesService.GetSpeciesAsync(includeInactive);
        Response.Headers.CacheControl = "private, max-age=300";

        return Ok(species);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<SpeciesResponseDto>> GetSpeciesById(Guid id)
    {
        var species = await _speciesService.GetSpeciesByIdAsync(id);

        if (species is null)
        {
            return NotFound();
        }

        return Ok(species);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SpeciesResponseDto>> CreateSpecies(
        CreateSpeciesRequestDto request)
    {
        var species = await _speciesService.CreateSpeciesAsync(request);
        await RecordAuditAsync("Species", species.Id.ToString(), "created");

        return CreatedAtAction(
            nameof(GetSpeciesById),
            new { id = species.Id },
            species);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateSpecies(Guid id)
    {
        var deactivated = await _speciesService.DeactivateSpeciesAsync(id);

        if (!deactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Species", id.ToString(), "deactivated");
        return NoContent();
    }

    [HttpPatch("{id:guid}/reactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReactivateSpecies(Guid id)
    {
        var reactivated = await _speciesService.ReactivateSpeciesAsync(id);
        if (!reactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Species", id.ToString(), "reactivated");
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
