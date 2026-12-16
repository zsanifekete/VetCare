using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Dashboard;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        if (User.IsInRole("Admin"))
        {
            AdminDashboardResponseDto adminDashboard =
                await _dashboardService.GetAdminDashboardAsync();
            return Ok(adminDashboard);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var isPetOwner = User.IsInRole("PetOwner");
        var isVeterinarian = User.IsInRole("Veterinarian");

        var dashboard = await _dashboardService.GetDashboardAsync(
            userId,
            isPetOwner,
            isVeterinarian);

        return Ok(dashboard);
    }
}
