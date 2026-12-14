
using VetCare.Application.DTOs.Examinations;

namespace VetCare.Application.Interfaces;

public interface IExaminationService
{
    Task<ExaminationResponseDto> CreateExaminationAsync(
        CreateExaminationRequestDto request,
        string veterinarianId);

    Task<IReadOnlyList<ExaminationResponseDto>> GetExaminationsAsync(
        string? ownerId);

    Task<ExaminationResponseDto?> GetExaminationByIdAsync(
        Guid id,
        string? ownerId);

    Task<ExaminationResponseDto?> UpdateExaminationAsync(
        Guid id,
        UpdateExaminationRequestDto request);
}
