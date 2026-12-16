
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Examinations;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "NonAdmin")]
public class ExaminationsController : ControllerBase
{
    private readonly IExaminationService _examinationService;

    public ExaminationsController(
        IExaminationService examinationService)
    {
        _examinationService = examinationService;
    }

    [HttpPost]
    [Authorize(Roles = "Veterinarian")]
    public async Task<IActionResult> CreateExamination(
        CreateExaminationRequestDto request)
    {
        var veterinarianId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(veterinarianId))
        {
            return Unauthorized();
        }

        var examination =
            await _examinationService.CreateExaminationAsync(
                request,
                veterinarianId);

        return CreatedAtAction(
            nameof(GetExaminationById),
            new { id = examination.Id },
            examination);
    }

    [HttpGet]
    [Authorize(Roles = "Veterinarian,Assistant,PetOwner")]
    public async Task<IActionResult> GetExaminations()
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

        var examinations =
            await _examinationService.GetExaminationsAsync(ownerId);

        return Ok(examinations);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Veterinarian,Assistant,PetOwner")]
    public async Task<IActionResult> GetExaminationById(Guid id)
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

        var examination =
            await _examinationService.GetExaminationByIdAsync(
                id,
                ownerId);

        if (examination is null)
        {
            return NotFound();
        }

        return Ok(examination);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Veterinarian")]
    public async Task<IActionResult> UpdateExamination(
        Guid id,
        UpdateExaminationRequestDto request)
    {
        var examination =
            await _examinationService.UpdateExaminationAsync(
                id,
                request);

        if (examination is null)
        {
            return NotFound();
        }

        return Ok(examination);
    }
}
