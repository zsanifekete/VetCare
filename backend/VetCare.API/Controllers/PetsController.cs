
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Pets;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly IPetService _petService;

    public PetsController(IPetService petService)
    {
        _petService = petService;
    }

    [HttpPost]
    [Authorize(Roles = "PetOwner,Assistant")]
    public async Task<IActionResult> CreatePet(
        CreatePetRequestDto request)
    {
        string ownerId;

        if (User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException();
        }
        else
        {
            ownerId = request.OwnerId
                ?? throw new ApplicationValidationException(
                    "Owner ID is required for assistant users.");
        }

        var pet = await _petService.CreatePetAsync(request, ownerId);

        return CreatedAtAction(
            nameof(GetPetById),
            new { id = pet.Id },
            pet);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,PetOwner,Assistant,Veterinarian")]
    public async Task<IActionResult> GetPets()
    {
        string? ownerId = null;

        if (User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
        }

        var pets = await _petService.GetPetsAsync(ownerId);

        return Ok(pets);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,PetOwner,Assistant,Veterinarian")]
    public async Task<IActionResult> GetPetById(Guid id)
    {
        string? ownerId = null;

        if (User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
        }

        var pet = await _petService.GetPetByIdAsync(id, ownerId);

        if (pet is null)
        {
            return NotFound();
        }

        return Ok(pet);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "PetOwner,Assistant")]
    public async Task<IActionResult> UpdatePet(
        Guid id,
        UpdatePetRequestDto request)
    {
        string? ownerId = null;

        if (User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
        }

        var pet = await _petService.UpdatePetAsync(
            id,
            request,
            ownerId);

        if (pet is null)
        {
            return NotFound();
        }

        return Ok(pet);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "PetOwner,Assistant")]
    public async Task<IActionResult> DeactivatePet(Guid id)
    {
        string? ownerId = null;

        if (User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
        }

        var result = await _petService.DeactivatePetAsync(id, ownerId);

        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}
