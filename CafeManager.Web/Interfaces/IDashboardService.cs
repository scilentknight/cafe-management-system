using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardDataAsync(string userId, string userRole);
}
