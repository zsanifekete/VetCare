
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.Examinations;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class ExaminationService : IExaminationService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IValidator<CreateExaminationRequestDto> _createValidator;
    private readonly IValidator<UpdateExaminationRequestDto> _updateValidator;

    public ExaminationService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IValidator<CreateExaminationRequestDto> createValidator,
        IValidator<UpdateExaminationRequestDto> updateValidator)
    {
        _context = context;
        _userManager = userManager;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<ExaminationResponseDto> CreateExaminationAsync(
        CreateExaminationRequestDto request,
        string veterinarianId)
    {
        var validationResult =
            await _createValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var veterinarian = await _userManager.FindByIdAsync(veterinarianId);

        if (veterinarian is null ||
            !veterinarian.IsActive ||
            !await _userManager.IsInRoleAsync(veterinarian, "Veterinarian"))
        {
            throw new ApplicationValidationException(
                "The specified veterinarian is invalid.");
        }

        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == request.PetId && p.IsActive);

        if (pet is null)
        {
            throw new ApplicationValidationException(
                "The specified pet does not exist or is inactive.");
        }

        var examination = new Examination
        {
            PetId = request.PetId,
            VeterinarianId = veterinarianId,
            ExaminationDate = request.ExaminationDate,
            ExaminationType = request.ExaminationType,
            Diagnosis = request.Diagnosis?.Trim(),
            Treatment = request.Treatment?.Trim(),
            Notes = request.Notes?.Trim()
        };

        _context.Examinations.Add(examination);
        await _context.SaveChangesAsync();

        return MapToResponse(examination);
    }

    public async Task<IReadOnlyList<ExaminationResponseDto>> GetExaminationsAsync(
        string? ownerId)
    {
        var query = _context.Examinations
            .AsNoTracking();

        if (ownerId is not null)
        {
            query = query.Where(e =>
                _context.Pets.Any(p =>
                    p.Id == e.PetId &&
                    p.OwnerId == ownerId));
        }

        var examinations = await query
            .OrderByDescending(e => e.ExaminationDate)
            .ToListAsync();

        return examinations
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<ExaminationResponseDto?> GetExaminationByIdAsync(
        Guid id,
        string? ownerId)
    {
        var query = _context.Examinations
            .AsNoTracking()
            .Where(e => e.Id == id);

        if (ownerId is not null)
        {
            query = query.Where(e =>
                _context.Pets.Any(p =>
                    p.Id == e.PetId &&
                    p.OwnerId == ownerId));
        }

        var examination = await query.FirstOrDefaultAsync();

        return examination is null
            ? null
            : MapToResponse(examination);
    }

    public async Task<ExaminationResponseDto?> UpdateExaminationAsync(
        Guid id,
        UpdateExaminationRequestDto request)
    {
        var validationResult =
            await _updateValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new ApplicationValidationException(
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var examination = await _context.Examinations
            .FirstOrDefaultAsync(e => e.Id == id);

        if (examination is null)
        {
            return null;
        }

        examination.ExaminationDate = request.ExaminationDate;
        examination.ExaminationType = request.ExaminationType;
        examination.Diagnosis = request.Diagnosis?.Trim();
        examination.Treatment = request.Treatment?.Trim();
        examination.Notes = request.Notes?.Trim();
        examination.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(examination);
    }

    private static ExaminationResponseDto MapToResponse(
        Examination examination)
    {
        return new ExaminationResponseDto
        {
            Id = examination.Id,
            PetId = examination.PetId,
            VeterinarianId = examination.VeterinarianId,
            ExaminationDate = examination.ExaminationDate,
            ExaminationType = examination.ExaminationType,
            Diagnosis = examination.Diagnosis,
            Treatment = examination.Treatment,
            Notes = examination.Notes,
            CreatedAt = examination.CreatedAt,
            UpdatedAt = examination.UpdatedAt
        };
    }
}
