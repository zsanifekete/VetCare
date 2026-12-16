using VetCare.Application.DTOs.Admin;

namespace VetCare.Application.Interfaces;

public interface IAdminDataService
{
    Task<ClinicSettingsDto?> GetClinicSettingsAsync();

    Task<ClinicSettingsDto> UpdateClinicSettingsAsync(
        UpdateClinicSettingsRequestDto request);

    Task<AdminReportResponseDto> GetReportsAsync(
        DateOnly? fromDate,
        DateOnly? toDate);

    Task<IReadOnlyList<AuditLogDto>> GetAuditLogAsync(int skip, int take);

    Task RecordAuditAsync(
        string actorId,
        string actorName,
        string action,
        string entityType,
        string entityId);
}
