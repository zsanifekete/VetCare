using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VetCare.Application.DTOs.Dashboard;
using VetCare.Application.Interfaces;
using VetCare.Domain.Enums;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public DashboardService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        _context = context;
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task<AdminDashboardResponseDto> GetAdminDashboardAsync()
    {
        var (now, today, tomorrow) = await GetClinicDateRangeAsync();
        var activeOwners = (await _userManager.GetUsersInRoleAsync("PetOwner"))
            .Count(user => user.IsActive);
        var activePets = await _context.Pets
            .AsNoTracking()
            .CountAsync(pet => pet.IsActive);

        var appointments = _context.Appointments.AsNoTracking();
        var todayAppointments = await appointments.CountAsync(appointment =>
            appointment.StartAt >= today &&
            appointment.StartAt < tomorrow &&
            appointment.Status != AppointmentStatus.Cancelled);
        var upcomingQuery = appointments.Where(appointment =>
            appointment.StartAt >= now &&
            (appointment.Status == AppointmentStatus.Scheduled ||
             appointment.Status == AppointmentStatus.Confirmed));
        var upcomingAppointments = await upcomingQuery.CountAsync();
        var upcomingAppointmentsList = await upcomingQuery
            .OrderBy(appointment => appointment.StartAt)
            .Take(5)
            .Select(appointment => new UpcomingAppointmentDto
            {
                Id = appointment.Id,
                PetId = appointment.PetId,
                PetName = _context.Pets
                    .Where(pet => pet.Id == appointment.PetId)
                    .Select(pet => pet.Name)
                    .FirstOrDefault() ?? string.Empty,
                OwnerName = _context.Pets
                    .Where(pet => pet.Id == appointment.PetId)
                    .Join(
                        _context.Users,
                        pet => pet.OwnerId,
                        user => user.Id,
                        (pet, user) => user.FirstName + " " + user.LastName)
                    .FirstOrDefault() ?? string.Empty,
                VeterinarianName = _context.Users
                    .Where(user => user.Id == appointment.VeterinarianId)
                    .Select(user => user.FirstName + " " + user.LastName)
                    .FirstOrDefault() ?? string.Empty,
                StartAt = appointment.StartAt,
                EndAt = appointment.EndAt,
                AppointmentType = appointment.AppointmentType,
                Status = appointment.Status,
                Reason = appointment.Reason
            })
            .ToListAsync();

        return new AdminDashboardResponseDto
        {
            ActiveOwners = activeOwners,
            ActivePets = activePets,
            TodayAppointments = todayAppointments,
            UpcomingAppointments = upcomingAppointments,
            UpcomingAppointmentsList = upcomingAppointmentsList
        };
    }

    public async Task<DashboardResponseDto> GetDashboardAsync(
        string? userId,
        bool isPetOwner,
        bool isVeterinarian)
    {
        if (isPetOwner && string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException(
                "A pet owner must be authenticated to access the dashboard.");
        }

        var (now, today, tomorrow) = await GetClinicDateRangeAsync();
        var petsQuery = _context.Pets
            .AsNoTracking()
            .Where(p => p.IsActive);

        var appointmentsQuery = _context.Appointments
            .AsNoTracking();

        var examinationsQuery = _context.Examinations
            .AsNoTracking();

        if (isPetOwner)
        {
            petsQuery = petsQuery.Where(p => p.OwnerId == userId);

            appointmentsQuery = appointmentsQuery.Where(a =>
                _context.Pets.Any(p =>
                    p.Id == a.PetId &&
                    p.OwnerId == userId));

            examinationsQuery = examinationsQuery.Where(e =>
                _context.Pets.Any(p =>
                    p.Id == e.PetId &&
                    p.OwnerId == userId));
        }

        if (isVeterinarian)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new UnauthorizedAccessException(
                    "A veterinarian must be authenticated to access the dashboard.");
            }

            appointmentsQuery = appointmentsQuery.Where(a =>
                a.VeterinarianId == userId);

            examinationsQuery = examinationsQuery.Where(e =>
                e.VeterinarianId == userId);
        }

        var activePets = await petsQuery.CountAsync();

        var activeOwners = 0;

        if (!isPetOwner)
        {
            var owners = await _userManager.GetUsersInRoleAsync("PetOwner");

            activeOwners = owners.Count(user => user.IsActive);
        }

        var todayAppointments = await appointmentsQuery
            .CountAsync(a =>
                a.StartAt >= today &&
                a.StartAt < tomorrow &&
                a.Status != AppointmentStatus.Cancelled);

        var upcomingAppointments = await appointmentsQuery
            .CountAsync(a =>
                a.StartAt >= now &&
                (a.Status == AppointmentStatus.Scheduled ||
                 a.Status == AppointmentStatus.Confirmed));

        var totalExaminations = await examinationsQuery.CountAsync();

        var upcomingAppointmentsList = await appointmentsQuery
            .Where(a =>
                a.StartAt >= now &&
                (a.Status == AppointmentStatus.Scheduled ||
                 a.Status == AppointmentStatus.Confirmed))
            .OrderBy(a => a.StartAt)
            .Take(5)
            .Select(a => new UpcomingAppointmentDto
            {
                Id = a.Id,
                PetId = a.PetId,
                PetName = _context.Pets
                    .Where(p => p.Id == a.PetId)
                    .Select(p => p.Name)
                    .FirstOrDefault() ?? string.Empty,
                OwnerName = _context.Pets
                    .Where(p => p.Id == a.PetId)
                    .Join(
                        _context.Users,
                        p => p.OwnerId,
                        u => u.Id,
                        (p, u) => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? string.Empty,
                VeterinarianName = _context.Users
                    .Where(u => u.Id == a.VeterinarianId)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? string.Empty,
                StartAt = a.StartAt,
                EndAt = a.EndAt,
                AppointmentType = a.AppointmentType,
                Status = a.Status,
                Reason = a.Reason
            })
            .ToListAsync();

        var recentExaminations = await examinationsQuery
            .OrderByDescending(e => e.ExaminationDate)
            .Take(5)
            .Select(e => new RecentExaminationDto
            {
                Id = e.Id,
                PetId = e.PetId,
                PetName = _context.Pets
                    .Where(p => p.Id == e.PetId)
                    .Select(p => p.Name)
                    .FirstOrDefault() ?? string.Empty,
                VeterinarianName = _context.Users
                    .Where(u => u.Id == e.VeterinarianId)
                    .Select(u => u.FirstName + " " + u.LastName)
                    .FirstOrDefault() ?? string.Empty,
                ExaminationDate = e.ExaminationDate,
                ExaminationType = e.ExaminationType,
                Diagnosis = e.Diagnosis,
                Treatment = e.Treatment
            })
            .ToListAsync();

        return new DashboardResponseDto
        {
            ActiveOwners = activeOwners,
            ActivePets = activePets,
            TodayAppointments = todayAppointments,
            UpcomingAppointments = upcomingAppointments,
            TotalExaminations = totalExaminations,
            UpcomingAppointmentsList = upcomingAppointmentsList,
            RecentExaminations = recentExaminations
        };
    }

    private async Task<(DateTime Now, DateTime Today, DateTime Tomorrow)> GetClinicDateRangeAsync()
    {
        var now = DateTime.UtcNow;
        var clinicTimeZoneId = await _context.ClinicSettings
            .AsNoTracking()
            .Where(settings => settings.Id == 1)
            .Select(settings => settings.TimeZoneId)
            .FirstOrDefaultAsync()
            ?? _configuration["Clinic:TimeZoneId"]
            ?? "Europe/Budapest";
        var clinicTimeZone = TimeZoneInfo.FindSystemTimeZoneById(clinicTimeZoneId);
        var clinicNow = TimeZoneInfo.ConvertTimeFromUtc(now, clinicTimeZone);
        var localToday = DateTime.SpecifyKind(clinicNow.Date, DateTimeKind.Unspecified);
        var localTomorrow = localToday.AddDays(1);
        var today = TimeZoneInfo.ConvertTimeToUtc(localToday, clinicTimeZone);
        var tomorrow = TimeZoneInfo.ConvertTimeToUtc(localTomorrow, clinicTimeZone);
        return (now, today, tomorrow);
    }
}
