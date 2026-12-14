
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.Appointments;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Domain.Enums;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AppointmentService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<bool> CancelAppointmentAsync(
        Guid id,
        string? ownerId)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            return false;
        }

        if (ownerId is not null)
        {
            var isOwner = await _context.Pets.AnyAsync(p =>
                p.Id == appointment.PetId &&
                p.OwnerId == ownerId);

            if (!isOwner)
            {
                throw new ForbiddenException(
                    "You can only cancel appointments for your own pets.");
            }
        }

        if (appointment.Status == AppointmentStatus.Cancelled)
        {
            return true;
        }

        if (appointment.Status is AppointmentStatus.Completed
            or AppointmentStatus.NoShow)
        {
            throw new ConflictException(
                "Completed or missed appointments cannot be cancelled.");
        }

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<AppointmentResponseDto> CreateAppointmentAsync(
        CreateAppointmentRequestDto request,
        string? ownerId)
    {
        var pet = await _context.Pets
            .FirstOrDefaultAsync(p => p.Id == request.PetId && p.IsActive);

        if (pet is null)
        {
            throw new KeyNotFoundException("Pet not found or inactive.");
        }

        if (ownerId is not null && pet.OwnerId != ownerId)
        {
            throw new ForbiddenException(
                "You can only book appointments for your own pets.");
        }

        var veterinarian = await _userManager.FindByIdAsync(
            request.VeterinarianId);

        if (veterinarian is null || !veterinarian.IsActive)
        {
            throw new KeyNotFoundException(
                "Veterinarian not found or inactive.");
        }

        var veterinarianRoles = await _userManager.GetRolesAsync(veterinarian);

        if (!veterinarianRoles.Contains("Veterinarian"))
        {
            throw new ApplicationValidationException(
                "The selected user is not a veterinarian.");
        }

        var hasConflict = await _context.Appointments.AnyAsync(a =>
            (a.Status == AppointmentStatus.Scheduled ||
             a.Status == AppointmentStatus.Confirmed) &&
            (a.VeterinarianId == request.VeterinarianId ||
             a.PetId == request.PetId) &&
            a.StartAt < request.EndAt &&
            a.EndAt > request.StartAt);

        if (hasConflict)
        {
            throw new ConflictException(
                "The selected veterinarian or pet already has an appointment during this time.");
        }

        var appointment = new Appointment
        {
            PetId = request.PetId,
            VeterinarianId = request.VeterinarianId,
            StartAt = request.StartAt,
            EndAt = request.EndAt,
            AppointmentType = request.AppointmentType,
            Status = AppointmentStatus.Scheduled,
            Reason = request.Reason
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        return MapToResponse(appointment);
    }

    public async Task<AppointmentResponseDto?> GetAppointmentByIdAsync(
        Guid id,
        string? ownerId,
        string? veterinarianId)
    {
        var query = _context.Appointments
            .AsNoTracking()
            .Where(a => a.Id == id);

        if (ownerId is not null)
        {
            query = query.Where(a =>
                _context.Pets.Any(p =>
                    p.Id == a.PetId &&
                    p.OwnerId == ownerId));
        }

        if (veterinarianId is not null)
        {
            query = query.Where(a =>
                a.VeterinarianId == veterinarianId);
        }

        return await query
            .Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                PetId = a.PetId,
                VeterinarianId = a.VeterinarianId,
                StartAt = a.StartAt,
                EndAt = a.EndAt,
                AppointmentType = a.AppointmentType,
                Status = a.Status,
                Reason = a.Reason,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<AppointmentResponseDto>> GetAppointmentsAsync(
        string? ownerId,
        string? veterinarianId)
    {
        var query = _context.Appointments
            .AsNoTracking()
            .AsQueryable();

        if (ownerId is not null)
        {
            query = query.Where(a =>
                _context.Pets.Any(p =>
                    p.Id == a.PetId &&
                    p.OwnerId == ownerId));
        }

        if (veterinarianId is not null)
        {
            query = query.Where(a =>
                a.VeterinarianId == veterinarianId);
        }

        return await query
            .OrderBy(a => a.StartAt)
            .Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                PetId = a.PetId,
                VeterinarianId = a.VeterinarianId,
                StartAt = a.StartAt,
                EndAt = a.EndAt,
                AppointmentType = a.AppointmentType,
                Status = a.Status,
                Reason = a.Reason,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<AppointmentResponseDto?> UpdateAppointmentAsync(
        Guid id,
        UpdateAppointmentRequestDto request)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            return null;
        }

        if (appointment.Status is AppointmentStatus.Completed
            or AppointmentStatus.Cancelled
            or AppointmentStatus.NoShow)
        {
            throw new ConflictException(
                "A completed, cancelled or missed appointment cannot be updated.");
        }

        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == appointment.PetId && p.IsActive);

        if (pet is null)
        {
            throw new KeyNotFoundException(
                "Pet not found or inactive.");
        }

        var veterinarian = await _userManager.FindByIdAsync(
            request.VeterinarianId);

        if (veterinarian is null || !veterinarian.IsActive)
        {
            throw new KeyNotFoundException(
                "Veterinarian not found or inactive.");
        }

        var veterinarianRoles = await _userManager.GetRolesAsync(veterinarian);

        if (!veterinarianRoles.Contains("Veterinarian"))
        {
            throw new ApplicationValidationException(
                "The selected user is not a veterinarian.");
        }

        var hasConflict = await _context.Appointments.AnyAsync(a =>
            a.Id != id &&
            (a.Status == AppointmentStatus.Scheduled ||
             a.Status == AppointmentStatus.Confirmed) &&
            (a.VeterinarianId == request.VeterinarianId ||
             a.PetId == appointment.PetId) &&
            a.StartAt < request.EndAt &&
            a.EndAt > request.StartAt);

        if (hasConflict)
        {
            throw new ConflictException(
                "The selected veterinarian or pet already has an appointment during this time.");
        }

        appointment.VeterinarianId = request.VeterinarianId;
        appointment.StartAt = request.StartAt;
        appointment.EndAt = request.EndAt;
        appointment.AppointmentType = request.AppointmentType;
        appointment.Reason = request.Reason;
        appointment.Notes = request.Notes;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(appointment);
    }

    public async Task<AppointmentResponseDto?> UpdateAppointmentStatusAsync(
        Guid id,
        UpdateAppointmentStatusRequestDto request,
        string? veterinarianId)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            return null;
        }

        if (veterinarianId is not null &&
            appointment.VeterinarianId != veterinarianId)
        {
            throw new ForbiddenException(
                "You can only update the status of your own appointments.");
        }

        var isValidTransition = appointment.Status switch
        {
            AppointmentStatus.Scheduled =>
                request.Status is AppointmentStatus.Confirmed
                    or AppointmentStatus.Cancelled
                    or AppointmentStatus.NoShow,

            AppointmentStatus.Confirmed =>
                request.Status is AppointmentStatus.Completed
                    or AppointmentStatus.Cancelled
                    or AppointmentStatus.NoShow,

            _ => false
        };

        if (!isValidTransition)
        {
            throw new ConflictException(
                "The requested appointment status transition is not allowed.");
        }

        appointment.Status = request.Status;
        appointment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(appointment);
    }

    private static AppointmentResponseDto MapToResponse(
        Appointment appointment)
    {
        return new AppointmentResponseDto
        {
            Id = appointment.Id,
            PetId = appointment.PetId,
            VeterinarianId = appointment.VeterinarianId,
            StartAt = appointment.StartAt,
            EndAt = appointment.EndAt,
            AppointmentType = appointment.AppointmentType,
            Status = appointment.Status,
            Reason = appointment.Reason,
            Notes = appointment.Notes,
            CreatedAt = appointment.CreatedAt,
            UpdatedAt = appointment.UpdatedAt
        };
    }
}
