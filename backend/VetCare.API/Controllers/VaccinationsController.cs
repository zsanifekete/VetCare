
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VetCare.Application.DTOs.Vaccinations;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Authorize(Policy = "NonAdmin")]
public class VaccinationsController : ControllerBase
{
    private readonly IVaccinationService _vaccinationService;

    public VaccinationsController(
        IVaccinationService vaccinationService)
    {
        _vaccinationService = vaccinationService;
    }

    [HttpPost]
    [Authorize(Roles = "Veterinarian")]
    public async Task<ActionResult<VaccinationResponseDto>> Create(
        [FromBody] CreateVaccinationRequestDto request)
    {
        var veterinarianId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(veterinarianId))
        {
            return Unauthorized();
        }

        var result = await _vaccinationService.CreateVaccinationAsync(
            request,
            veterinarianId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet]
    [Authorize(Roles = "Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<IReadOnlyList<VaccinationResponseDto>>>
        GetAll([FromQuery] Guid? petId)
    {
        var ownerId = User.IsInRole("PetOwner")
            ? User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        var result = await _vaccinationService.GetVaccinationsAsync(
            petId,
            ownerId);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<VaccinationResponseDto>> GetById(
        Guid id)
    {
        var ownerId = User.IsInRole("PetOwner")
            ? User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        var result = await _vaccinationService.GetVaccinationByIdAsync(
            id,
            ownerId);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Veterinarian")]
    public async Task<ActionResult<VaccinationResponseDto>> Update(
        Guid id,
        [FromBody] UpdateVaccinationRequestDto request)
    {
        var result = await _vaccinationService.UpdateVaccinationAsync(
            id,
            request);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}
