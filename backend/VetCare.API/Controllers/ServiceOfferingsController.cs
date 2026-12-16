using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Admin;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceOfferingsController : ControllerBase
{
    private readonly IServiceOfferingService _service;
    private readonly IAdminDataService _adminDataService;

    public ServiceOfferingsController(
        IServiceOfferingService service,
        IAdminDataService adminDataService)
    {
        _service = service;
        _adminDataService = adminDataService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ServiceOfferingDto>>> Get(
        [FromQuery] bool includeInactive = false)
    {
        if (includeInactive && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        return Ok(await _service.GetServiceOfferingsAsync(includeInactive));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ServiceOfferingDto>> GetById(
        Guid id,
        [FromQuery] bool includeInactive = false)
    {
        if (includeInactive && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var service = await _service.GetServiceOfferingByIdAsync(
            id,
            includeInactive);
        return service is null ? NotFound() : Ok(service);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ServiceOfferingDto>> Create(
        SaveServiceOfferingRequestDto request)
    {
        var service = await _service.CreateServiceOfferingAsync(request);
        await RecordAuditAsync("ServiceOffering", service.Id.ToString(), "created");
        return CreatedAtAction(nameof(GetById), new { id = service.Id }, service);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ServiceOfferingDto>> Update(
        Guid id,
        SaveServiceOfferingRequestDto request)
    {
        var service = await _service.UpdateServiceOfferingAsync(id, request);
        if (service is null)
        {
            return NotFound();
        }

        await RecordAuditAsync("ServiceOffering", id.ToString(), "updated");
        return Ok(service);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var updated = await _service.DeactivateServiceOfferingAsync(id);
        if (!updated)
        {
            return NotFound();
        }

        await RecordAuditAsync("ServiceOffering", id.ToString(), "deactivated");
        return NoContent();
    }

    [HttpPatch("{id:guid}/reactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reactivate(Guid id)
    {
        var updated = await _service.ReactivateServiceOfferingAsync(id);
        if (!updated)
        {
            return NotFound();
        }

        await RecordAuditAsync("ServiceOffering", id.ToString(), "reactivated");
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
