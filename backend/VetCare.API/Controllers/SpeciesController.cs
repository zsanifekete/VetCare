
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Species;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpeciesController : ControllerBase
{
    private readonly ISpeciesService _speciesService;

    public SpeciesController(ISpeciesService speciesService)
    {
        _speciesService = speciesService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<IReadOnlyList<SpeciesResponseDto>>> GetSpecies()
    {
        var species = await _speciesService.GetSpeciesAsync();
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

        return NoContent();
    }
}
