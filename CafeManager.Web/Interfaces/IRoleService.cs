using CafeManager.Web.Helpers;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IRoleService
{
    Task<PaginatedList<RoleListViewModel>> GetRolesAsync(string searchString, int pageIndex, int pageSize);
    Task<RoleFormViewModel?> GetRoleByIdAsync(string id);
    Task<bool> CreateRoleAsync(RoleFormViewModel model);
    Task<bool> UpdateRoleAsync(RoleFormViewModel model);
    Task<bool> DeleteRoleAsync(string id);
    Task<bool> ToggleRoleActiveAsync(string id);
}
