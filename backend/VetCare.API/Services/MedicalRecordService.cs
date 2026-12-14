
using Microsoft.EntityFrameworkCore;
using VetCare.Application.DTOs.MedicalRecords;
using VetCare.Application.Exceptions;
using VetCare.Application.Interfaces;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Identity;
using VetCare.Infrastructure.Persistence;

namespace VetCare.API.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly ApplicationDbContext _context;

    public MedicalRecordService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MedicalRecordResponseDto> CreateMedicalRecordAsync(
        CreateMedicalRecordRequestDto request,
        string createdByUserId)
    {
        var pet = await _context.Pets
            .FirstOrDefaultAsync(p => p.Id == request.PetId && p.IsActive);

        if (pet is null)
        {
            throw new KeyNotFoundException(
                "The pet does not exist or is inactive.");
        }

        var veterinarian = await _context.Users
            .OfType<ApplicationUser>()
            .FirstOrDefaultAsync(
                user => user.Id == createdByUserId && user.IsActive);

        if (veterinarian is null)
        {
            throw new KeyNotFoundException(
                "The user does not exist or is inactive.");
        }

        var record = new MedicalRecord
        {
            PetId = request.PetId,
            RecordType = request.RecordType,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            RecordedAt = request.RecordedAt,
            CreatedByUserId = createdByUserId
        };

        _context.MedicalRecords.Add(record);

        await _context.SaveChangesAsync();

        return MapToResponse(record);
    }

    public async Task<IReadOnlyList<MedicalTimelineItemDto>>
        GetMedicalTimelineAsync(Guid petId, string? ownerId)
    {
        var pet = await _context.Pets
            .FirstOrDefaultAsync(p => p.Id == petId && p.IsActive);

        if (pet is null)
        {
            throw new KeyNotFoundException(
                "The pet does not exist or is inactive.");
        }

        if (ownerId is not null && pet.OwnerId != ownerId)
        {
            throw new ForbiddenException(
                "You are not allowed to access this pet's medical records.");
        }

        var examinations = await _context.Examinations
            .AsNoTracking()
            .Where(examination => examination.PetId == petId)
            .Select(examination => new MedicalTimelineItemDto
            {
                Id = examination.Id,
                PetId = examination.PetId,
                EntryType = "Examination",
                Date = examination.ExaminationDate,
                Title = examination.ExaminationType.ToString(),
                Description = string.Join(
                    Environment.NewLine,
                    new[]
                    {
                        examination.Diagnosis,
                        examination.Treatment,
                        examination.Notes
                    }.Where(value => !string.IsNullOrWhiteSpace(value))),
                ExaminationType = examination.ExaminationType,
                VeterinarianId = examination.VeterinarianId
            })
            .ToListAsync();

        var medicalRecords = await _context.MedicalRecords
            .AsNoTracking()
            .Where(record => record.PetId == petId)
            .Select(record => new MedicalTimelineItemDto
            {
                Id = record.Id,
                PetId = record.PetId,
                EntryType = "MedicalRecord",
                Date = record.RecordedAt,
                Title = record.Title,
                Description = record.Description,
                RecordType = record.RecordType,
                CreatedByUserId = record.CreatedByUserId
            })
            .ToListAsync();

        return examinations
            .Concat(medicalRecords)
            .OrderByDescending(item => item.Date)
            .ToList();
    }

    public async Task<MedicalRecordResponseDto?> GetMedicalRecordByIdAsync(
        Guid id,
        string? ownerId)
    {
        var query = _context.MedicalRecords
            .AsNoTracking()
            .AsQueryable();

        if (ownerId is not null)
        {
            query = query.Where(record =>
                record.PetId != Guid.Empty &&
                _context.Pets.Any(pet =>
                    pet.Id == record.PetId &&
                    pet.OwnerId == ownerId));
        }

        var record = await query.FirstOrDefaultAsync(
            record => record.Id == id);

        return record is null ? null : MapToResponse(record);
    }

    public async Task<MedicalRecordResponseDto?> UpdateMedicalRecordAsync(
        Guid id,
        UpdateMedicalRecordRequestDto request)
    {
        var record = await _context.MedicalRecords
            .FirstOrDefaultAsync(record => record.Id == id);

        if (record is null)
        {
            return null;
        }

        record.RecordType = request.RecordType;
        record.Title = request.Title.Trim();
        record.Description = request.Description.Trim();
        record.RecordedAt = request.RecordedAt;
        record.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(record);
    }

    private static MedicalRecordResponseDto MapToResponse(
        MedicalRecord record)
    {
        return new MedicalRecordResponseDto
        {
            Id = record.Id,
            PetId = record.PetId,
            RecordType = record.RecordType,
            Title = record.Title,
            Description = record.Description,
            RecordedAt = record.RecordedAt,
            CreatedByUserId = record.CreatedByUserId,
            CreatedAt = record.CreatedAt,
            UpdatedAt = record.UpdatedAt
        };
    }
}
