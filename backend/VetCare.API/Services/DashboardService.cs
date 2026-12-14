using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

    public DashboardService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<DashboardResponseDto> GetDashboardAsync(
        string? userId,
        bool isPetOwner)
    {
        if (isPetOwner && string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException(
                "A pet owner must be authenticated to access the dashboard.");
        }

        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);
        var now = DateTime.UtcNow;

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
                a.StartAt < tomorrow);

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
}