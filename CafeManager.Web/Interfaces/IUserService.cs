using CafeManager.Web.Helpers;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IUserService
{
    Task<PaginatedList<UserListViewModel>> GetUsersAsync(string searchString, int pageIndex, int pageSize);
    Task<UserFormViewModel?> GetUserByIdAsync(string id);
    Task<bool> CreateUserAsync(UserFormViewModel model);
    Task<bool> UpdateUserAsync(UserFormViewModel model);
    Task<bool> DeleteUserAsync(string id);
    Task<bool> ToggleUserStatusAsync(string id);
    Task<IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> GetRolesSelectListAsync();
    Task<IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> GetActiveRolesSelectListAsync();
}
