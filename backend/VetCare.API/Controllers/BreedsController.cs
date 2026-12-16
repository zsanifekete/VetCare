
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Species;
using VetCare.Application.Interfaces;
using System.Security.Claims;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BreedsController : ControllerBase
{
    private readonly IBreedService _breedService;
    private readonly IAdminDataService _adminDataService;

    public BreedsController(
        IBreedService breedService,
        IAdminDataService adminDataService)
    {
        _breedService = breedService;
        _adminDataService = adminDataService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<IReadOnlyList<BreedResponseDto>>> GetBreeds(
        [FromQuery] Guid? speciesId,
        [FromQuery] bool includeInactive = false)
    {
        if (includeInactive && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var breeds = await _breedService.GetBreedsAsync(speciesId, includeInactive);
        Response.Headers.CacheControl = "private, max-age=300";

        return Ok(breeds);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<BreedResponseDto>> GetBreedById(Guid id)
    {
        var breed = await _breedService.GetBreedByIdAsync(id);

        if (breed is null)
        {
            return NotFound();
        }

        return Ok(breed);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BreedResponseDto>> CreateBreed(
        CreateBreedRequestDto request)
    {
        var breed = await _breedService.CreateBreedAsync(request);
        await RecordAuditAsync("Breed", breed.Id.ToString(), "created");

        return CreatedAtAction(
            nameof(GetBreedById),
            new { id = breed.Id },
            breed);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeactivateBreed(Guid id)
    {
        var deactivated = await _breedService.DeactivateBreedAsync(id);

        if (!deactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Breed", id.ToString(), "deactivated");
        return NoContent();
    }

    [HttpPatch("{id:guid}/reactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReactivateBreed(Guid id)
    {
        var reactivated = await _breedService.ReactivateBreedAsync(id);
        if (!reactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Breed", id.ToString(), "reactivated");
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
