using System.Threading.Tasks;
using VetCare.Application.DTOs.Dashboard;

namespace VetCare.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardResponseDto> GetDashboardAsync(
        string? userId,
        bool isPetOwner,
        bool isVeterinarian);
}
