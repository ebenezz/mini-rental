using MiniRent.Backend.Dtos.Dashboard;

namespace MiniRent.Backend.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}


