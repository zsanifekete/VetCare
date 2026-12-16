
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VetCare.Application.DTOs.MedicalRecords;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Authorize(Policy = "NonAdmin")]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _medicalRecordService;

    public MedicalRecordsController(
        IMedicalRecordService medicalRecordService)
    {
        _medicalRecordService = medicalRecordService;
    }

    [HttpPost]
    [Authorize(Roles = "Veterinarian")]
    public async Task<ActionResult<MedicalRecordResponseDto>> Create(
        [FromBody] CreateMedicalRecordRequestDto request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var result = await _medicalRecordService.CreateMedicalRecordAsync(
            request,
            userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet("pets/{petId:guid}/timeline")]
    [Authorize(Roles = "Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<IReadOnlyList<MedicalTimelineItemDto>>>
        GetTimeline(Guid petId)
    {
        var ownerId = User.IsInRole("PetOwner")
            ? User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        var result = await _medicalRecordService.GetMedicalTimelineAsync(
            petId,
            ownerId);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Veterinarian,Assistant,PetOwner")]
    public async Task<ActionResult<MedicalRecordResponseDto>> GetById(
        Guid id)
    {
        var ownerId = User.IsInRole("PetOwner")
            ? User.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

        var result = await _medicalRecordService.GetMedicalRecordByIdAsync(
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
    public async Task<ActionResult<MedicalRecordResponseDto>> Update(
        Guid id,
        [FromBody] UpdateMedicalRecordRequestDto request)
    {
        var result = await _medicalRecordService.UpdateMedicalRecordAsync(
            id,
            request);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}
