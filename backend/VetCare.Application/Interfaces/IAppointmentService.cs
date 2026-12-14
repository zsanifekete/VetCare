
using VetCare.Application.DTOs.Appointments;

namespace VetCare.Application.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentResponseDto> CreateAppointmentAsync(
        CreateAppointmentRequestDto request,
        string? ownerId);

    Task<IReadOnlyList<AppointmentResponseDto>> GetAppointmentsAsync(
        string? ownerId,
        string? veterinarianId);

    Task<AppointmentResponseDto?> GetAppointmentByIdAsync(
        Guid id,
        string? ownerId,
        string? veterinarianId);

    Task<AppointmentResponseDto?> UpdateAppointmentAsync(
        Guid id,
        UpdateAppointmentRequestDto request);

    Task<bool> CancelAppointmentAsync(
        Guid id,
        string? ownerId);

    Task<AppointmentResponseDto?> UpdateAppointmentStatusAsync(
        Guid id,
        UpdateAppointmentStatusRequestDto request,
        string? veterinarianId);
}
