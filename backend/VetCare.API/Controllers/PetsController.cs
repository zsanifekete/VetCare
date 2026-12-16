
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
    private readonly IAdminDataService _adminDataService;

    public PetsController(
        IPetService petService,
        IAdminDataService adminDataService)
    {
        _petService = petService;
        _adminDataService = adminDataService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,PetOwner,Assistant")]
    public async Task<IActionResult> CreatePet(
        CreatePetRequestDto request)
    {
        string ownerId;

        if (!User.IsInRole("Admin") && User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException();
        }
        else
        {
            ownerId = request.OwnerId
                ?? throw new ApplicationValidationException(
                    "Owner ID is required for staff users.");
        }

        var pet = await _petService.CreatePetAsync(request, ownerId);
        if (User.IsInRole("Admin"))
        {
            await RecordAuditAsync("Pet", pet.Id.ToString(), "created");
        }

        return CreatedAtAction(
            nameof(GetPetById),
            new { id = pet.Id },
            pet);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,PetOwner,Assistant,Veterinarian")]
    public async Task<IActionResult> GetPets([FromQuery] bool includeInactive = false)
    {
        if (includeInactive && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        string? ownerId = null;

        if (!User.IsInRole("Admin") && User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
        }

        var pets = await _petService.GetPetsAsync(
            ownerId,
            includeInactive && User.IsInRole("Admin"));

        return Ok(pets);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,PetOwner,Assistant,Veterinarian")]
    public async Task<IActionResult> GetPetById(Guid id)
    {
        string? ownerId = null;

        if (!User.IsInRole("Admin") && User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
        }

        var pet = await _petService.GetPetByIdAsync(
            id,
            ownerId,
            User.IsInRole("Admin"));

        if (pet is null)
        {
            return NotFound();
        }

        return Ok(pet);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,PetOwner,Assistant")]
    public async Task<IActionResult> UpdatePet(
        Guid id,
        UpdatePetRequestDto request)
    {
        string? ownerId = null;

        if (!User.IsInRole("Admin") && User.IsInRole("PetOwner"))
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
            ownerId,
            User.IsInRole("Admin"));

        if (pet is null)
        {
            return NotFound();
        }

        if (User.IsInRole("Admin"))
        {
            await RecordAuditAsync("Pet", id.ToString(), "updated");
        }

        return Ok(pet);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,PetOwner,Assistant")]
    public async Task<IActionResult> DeactivatePet(Guid id)
    {
        string? ownerId = null;

        if (!User.IsInRole("Admin") && User.IsInRole("PetOwner"))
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

        if (User.IsInRole("Admin"))
        {
            await RecordAuditAsync("Pet", id.ToString(), "deactivated");
        }

        return NoContent();
    }

    [HttpPatch("{id:guid}/reactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReactivatePet(Guid id)
    {
        var reactivated = await _petService.ReactivatePetAsync(id);
        if (!reactivated)
        {
            return NotFound();
        }

        await RecordAuditAsync("Pet", id.ToString(), "reactivated");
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
