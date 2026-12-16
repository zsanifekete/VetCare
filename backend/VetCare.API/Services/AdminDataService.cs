using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VetCare.Application.DTOs.Admin;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Domain.Enums;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class AdminDataService : IAdminDataService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AdminDataService(
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<ClinicSettingsDto?> GetClinicSettingsAsync()
    {
        var settings = await _context.ClinicSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == 1);
        return settings is null ? null : MapToDto(settings);
    }

    public async Task<ClinicSettingsDto> UpdateClinicSettingsAsync(
        UpdateClinicSettingsRequestDto request)
    {
        ValidateSettings(request);
        ValidateTimeZone(request.TimeZoneId);

        var settings = await _context.ClinicSettings
            .FirstOrDefaultAsync(item => item.Id == 1);
        if (settings is null)
        {
            settings = new ClinicSettings();
            _context.ClinicSettings.Add(settings);
        }

        settings.ClinicName = request.ClinicName.Trim();
        settings.Address = request.Address.Trim();
        settings.PhoneNumber = request.PhoneNumber.Trim();
        settings.Email = request.Email.Trim();
        settings.Website = request.Website.Trim();
        settings.OpeningHours = request.OpeningHours.Trim();
        settings.TimeZoneId = request.TimeZoneId.Trim();
        settings.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToDto(settings);
    }

    public async Task<AdminReportResponseDto> GetReportsAsync(
        DateOnly? requestedFromDate,
        DateOnly? requestedToDate)
    {
        var settings = await _context.ClinicSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == 1);
        var timeZoneId = settings?.TimeZoneId
            ?? _configuration["Clinic:TimeZoneId"]
            ?? "Europe/Budapest";
        var timeZone = FindTimeZone(timeZoneId);
        var clinicToday = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone));
        var fromDate = requestedFromDate ?? clinicToday.AddDays(-29);
        var toDate = requestedToDate ?? clinicToday;

        if (toDate < fromDate || toDate == DateOnly.MaxValue)
        {
            throw new ApplicationValidationException(
                "The report date range is invalid.");
        }

        var fromUtc = TimeZoneInfo.ConvertTimeToUtc(
            fromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified),
            timeZone);
        var toUtc = TimeZoneInfo.ConvertTimeToUtc(
            toDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified),
            timeZone);

        var petOwnerRoleId = await _context.Roles
            .Where(role => role.Name == "PetOwner")
            .Select(role => role.Id)
            .SingleAsync();
        var newOwners = await _context.Users
            .CountAsync(user =>
                user.CreatedAt >= fromUtc &&
                user.CreatedAt < toUtc &&
                _context.UserRoles.Any(userRole =>
                    userRole.UserId == user.Id &&
                    userRole.RoleId == petOwnerRoleId));
        var newPets = await _context.Pets.CountAsync(pet =>
            pet.CreatedAt >= fromUtc && pet.CreatedAt < toUtc);

        var appointmentCounts = await _context.Appointments
            .Where(appointment =>
                appointment.StartAt >= fromUtc &&
                appointment.StartAt < toUtc)
            .GroupBy(appointment => appointment.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToListAsync();
        var totalAppointments = appointmentCounts.Sum(item => item.Count);
        var scheduled = appointmentCounts.FirstOrDefault(item =>
            item.Status == AppointmentStatus.Scheduled)?.Count ?? 0;
        var confirmed = appointmentCounts.FirstOrDefault(item =>
            item.Status == AppointmentStatus.Confirmed)?.Count ?? 0;
        var completed = appointmentCounts.FirstOrDefault(item =>
            item.Status == AppointmentStatus.Completed)?.Count ?? 0;
        var cancelled = appointmentCounts.FirstOrDefault(item =>
            item.Status == AppointmentStatus.Cancelled)?.Count ?? 0;
        var noShow = appointmentCounts.FirstOrDefault(item =>
            item.Status == AppointmentStatus.NoShow)?.Count ?? 0;

        return new AdminReportResponseDto
        {
            FromDate = fromDate,
            ToDate = toDate,
            NewOwners = newOwners,
            NewPets = newPets,
            Appointments = totalAppointments,
            ScheduledAppointments = scheduled,
            ConfirmedAppointments = confirmed,
            CompletedAppointments = completed,
            CancelledAppointments = cancelled,
            NoShowAppointments = noShow
        };
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetAuditLogAsync(
        int skip,
        int take)
    {
        if (skip < 0 || take is < 1 or > 100)
        {
            throw new ApplicationValidationException(
                "Audit log pagination must use a non-negative offset and a page size between 1 and 100.");
        }

        return await _context.AuditLogEntries
            .AsNoTracking()
            .OrderByDescending(entry => entry.CreatedAt)
            .ThenByDescending(entry => entry.Id)
            .Skip(skip)
            .Take(take)
            .Select(entry => new AuditLogDto
            {
                Id = entry.Id,
                ActorId = entry.ActorId,
                ActorName = entry.ActorName,
                Action = entry.Action,
                EntityType = entry.EntityType,
                EntityId = entry.EntityId,
                CreatedAt = entry.CreatedAt
            })
            .ToListAsync();
    }

    public async Task RecordAuditAsync(
        string actorId,
        string actorName,
        string action,
        string entityType,
        string entityId)
    {
        if (string.IsNullOrWhiteSpace(actorId) ||
            string.IsNullOrWhiteSpace(action) ||
            string.IsNullOrWhiteSpace(entityType) ||
            string.IsNullOrWhiteSpace(entityId))
        {
            throw new ApplicationValidationException(
                "Audit records require an actor, action and target.");
        }

        _context.AuditLogEntries.Add(new AuditLogEntry
        {
            ActorId = actorId,
            ActorName = string.IsNullOrWhiteSpace(actorName) ? actorId : actorName.Trim(),
            Action = action.Trim(),
            EntityType = entityType.Trim(),
            EntityId = entityId.Trim()
        });
        await _context.SaveChangesAsync();
    }

    private static void ValidateSettings(UpdateClinicSettingsRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.ClinicName) ||
            request.ClinicName.Trim().Length > 160 ||
            request.Address is null ||
            request.Address.Trim().Length > 500 ||
            request.PhoneNumber is null ||
            request.PhoneNumber.Trim().Length > 40 ||
            request.Email is null ||
            request.Email.Trim().Length > 254 ||
            request.Website is null ||
            request.Website.Trim().Length > 300 ||
            request.OpeningHours is null ||
            request.OpeningHours.Trim().Length > 1000 ||
            string.IsNullOrWhiteSpace(request.TimeZoneId) ||
            request.TimeZoneId.Trim().Length > 100)
        {
            throw new ApplicationValidationException(
                "Clinic settings contain missing or overlong values.");
        }

        if (!string.IsNullOrWhiteSpace(request.Email) &&
            !new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
                .IsValid(request.Email))
        {
            throw new ApplicationValidationException(
                "The clinic email address is invalid.");
        }

        if (!string.IsNullOrWhiteSpace(request.Website) &&
            (!Uri.TryCreate(request.Website, UriKind.Absolute, out var website) ||
             website.Scheme is not ("http" or "https")))
        {
            throw new ApplicationValidationException(
                "The clinic website must be a valid HTTP or HTTPS address.");
        }
    }

    private static void ValidateTimeZone(string timeZoneId)
    {
        _ = FindTimeZone(timeZoneId);
    }

    private static TimeZoneInfo FindTimeZone(string timeZoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            throw new ApplicationValidationException(
                "The selected clinic time zone is not available.");
        }
        catch (InvalidTimeZoneException)
        {
            throw new ApplicationValidationException(
                "The selected clinic time zone is invalid.");
        }
    }

    private static ClinicSettingsDto MapToDto(ClinicSettings settings)
    {
        return new ClinicSettingsDto
        {
            ClinicName = settings.ClinicName,
            Address = settings.Address,
            PhoneNumber = settings.PhoneNumber,
            Email = settings.Email,
            Website = settings.Website,
            OpeningHours = settings.OpeningHours,
            TimeZoneId = settings.TimeZoneId,
            UpdatedAt = settings.UpdatedAt
        };
    }
}
