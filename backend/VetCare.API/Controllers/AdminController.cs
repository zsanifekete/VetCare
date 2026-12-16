using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Admin;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminDataService _adminDataService;

    public AdminController(IAdminDataService adminDataService)
    {
        _adminDataService = adminDataService;
    }

    [HttpGet("clinic-settings")]
    public async Task<ActionResult<ClinicSettingsDto>> GetClinicSettings()
    {
        var settings = await _adminDataService.GetClinicSettingsAsync();
        return Ok(settings);
    }

    [HttpPut("clinic-settings")]
    public async Task<ActionResult<ClinicSettingsDto>> UpdateClinicSettings(
        UpdateClinicSettingsRequestDto request)
    {
        var settings = await _adminDataService.UpdateClinicSettingsAsync(request);
        await RecordAuditAsync("ClinicSettings", "1", "updated");
        return Ok(settings);
    }

    [HttpGet("reports")]
    public async Task<ActionResult<AdminReportResponseDto>> GetReports(
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate)
    {
        var report = await _adminDataService.GetReportsAsync(fromDate, toDate);
        return Ok(report);
    }

    [HttpGet("audit-logs")]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetAuditLog(
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50)
    {
        return Ok(await _adminDataService.GetAuditLogAsync(skip, take));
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
