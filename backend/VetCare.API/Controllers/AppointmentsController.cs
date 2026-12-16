
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.DTOs.Appointments;
using VetCare.Application.Interfaces;

namespace VetCare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(
        IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpPost]
    [Authorize(Roles = "Assistant,PetOwner")]
    [Authorize(Policy = "NonAdmin")]
    public async Task<IActionResult> CreateAppointment(
        CreateAppointmentRequestDto request)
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

        var appointment =
            await _appointmentService.CreateAppointmentAsync(
                request,
                ownerId);

        return CreatedAtAction(
            nameof(GetAppointmentById),
            new { id = appointment.Id },
            appointment);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Assistant,Veterinarian,PetOwner")]
    public async Task<IActionResult> GetAppointments()
    {
        string? ownerId = null;
        string? veterinarianId = null;

        if (User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
        }

        if (User.IsInRole("Veterinarian"))
        {
            veterinarianId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(veterinarianId))
            {
                return Unauthorized();
            }
        }

        var appointments =
            await _appointmentService.GetAppointmentsAsync(
                ownerId,
                veterinarianId);

        return Ok(appointments);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Assistant,Veterinarian,PetOwner")]
    public async Task<IActionResult> GetAppointmentById(Guid id)
    {
        string? ownerId = null;
        string? veterinarianId = null;

        if (User.IsInRole("PetOwner"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(ownerId))
            {
                return Unauthorized();
            }
        }

        if (User.IsInRole("Veterinarian"))
        {
            veterinarianId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(veterinarianId))
            {
                return Unauthorized();
            }
        }

        var appointment =
            await _appointmentService.GetAppointmentByIdAsync(
                id,
                ownerId,
                veterinarianId);

        if (appointment is null)
        {
            return NotFound();
        }

        return Ok(appointment);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Assistant")]
    [Authorize(Policy = "NonAdmin")]
    public async Task<IActionResult> UpdateAppointment(
        Guid id,
        UpdateAppointmentRequestDto request)
    {
        var appointment =
            await _appointmentService.UpdateAppointmentAsync(
                id,
                request);

        if (appointment is null)
        {
            return NotFound();
        }

        return Ok(appointment);
    }

    [HttpPatch("{id:guid}/cancel")]
    [Authorize(Roles = "Admin,Assistant,PetOwner")]
    [Authorize(Policy = "NonAdmin")]
    public async Task<IActionResult> CancelAppointment(Guid id)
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

        var cancelled =
            await _appointmentService.CancelAppointmentAsync(
                id,
                ownerId);

        if (!cancelled)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin,Assistant,Veterinarian")]
    [Authorize(Policy = "NonAdmin")]
    public async Task<IActionResult> UpdateAppointmentStatus(
        Guid id,
        UpdateAppointmentStatusRequestDto request)
    {
        string? veterinarianId = null;

        if (User.IsInRole("Veterinarian"))
        {
            veterinarianId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(veterinarianId))
            {
                return Unauthorized();
            }
        }

        var appointment =
            await _appointmentService.UpdateAppointmentStatusAsync(
                id,
                request,
                veterinarianId);

        if (appointment is null)
        {
            return NotFound();
        }

        return Ok(appointment);
    }
}
