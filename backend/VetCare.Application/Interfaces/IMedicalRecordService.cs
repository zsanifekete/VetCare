
using VetCare.Application.DTOs.MedicalRecords;

namespace VetCare.Application.Interfaces;

public interface IMedicalRecordService
{
    Task<MedicalRecordResponseDto> CreateMedicalRecordAsync(
        CreateMedicalRecordRequestDto request,
        string createdByUserId);

    Task<IReadOnlyList<MedicalTimelineItemDto>> GetMedicalTimelineAsync(
        Guid petId,
        string? ownerId);

    Task<MedicalRecordResponseDto?> GetMedicalRecordByIdAsync(
        Guid id,
        string? ownerId);

    Task<MedicalRecordResponseDto?> UpdateMedicalRecordAsync(
        Guid id,
        UpdateMedicalRecordRequestDto request);
}
