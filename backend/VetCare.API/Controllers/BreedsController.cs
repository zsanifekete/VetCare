
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Species;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BreedsController : ControllerBase
{
    private readonly IBreedService _breedService;

    public BreedsController(IBreedService breedService)
    {
        _breedService = breedService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<IReadOnlyList<BreedResponseDto>>> GetBreeds(
        [FromQuery] Guid? speciesId)
    {
        var breeds = await _breedService.GetBreedsAsync(speciesId);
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

        return NoContent();
    }
}
