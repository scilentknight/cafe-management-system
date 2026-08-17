using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Authorization;
using CafeManager.Web.Entities;
using CafeManager.Web.Helpers;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IPermissionService _permissionService;
    private readonly IPermissionCache _permissionCache;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IPermissionService permissionService,
        IPermissionCache permissionCache)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _permissionService = permissionService;
        _permissionCache = permissionCache;
    }

    public async Task<PaginatedList<UserListViewModel>> GetUsersAsync(string searchString, int pageIndex, int pageSize)
    {
        var query = _userManager.Users.AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(u => u.FirstName.Contains(searchString) ||
                                     u.LastName.Contains(searchString) ||
                                     (u.Email != null && u.Email.Contains(searchString)));
        }

        query = query.OrderBy(u => u.FirstName).ThenBy(u => u.LastName);

        var count = await query.CountAsync();
        var users = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

        var viewModels = new List<UserListViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            viewModels.Add(new UserListViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                Phone = user.PhoneNumber ?? string.Empty,
                IsActive = user.IsActive,
                Roles = roles
            });
        }

        return new PaginatedList<UserListViewModel>(viewModels, count, pageIndex, pageSize);
    }

    public async Task<UserFormViewModel?> GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new UserFormViewModel
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            Phone = user.PhoneNumber,
            IsActive = user.IsActive,
            SelectedRoles = roles.ToList()
        };
    }

    public async Task<bool> CreateUserAsync(UserFormViewModel model)
    {
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhoneNumber = model.Phone,
            IsActive = model.IsActive,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password!);
        if (!result.Succeeded) return false;

        if (model.SelectedRoles.Count > 0)
        {
            await _userManager.AddToRolesAsync(user, model.SelectedRoles);
        }

        _permissionCache.Invalidate();
        return true;
    }

    public async Task<bool> UpdateUserAsync(UserFormViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.Id!);
        if (user == null) return false;

        // Guard: don't let deactivating or stripping the roles of the last
        // administratively-capable user leave the system unmanageable.
        if (!model.IsActive && user.IsActive &&
            await _permissionService.IsLastAdministrativeUserAsync(user.Id))
        {
            return false;
        }

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.Email = model.Email;
        user.UserName = model.Email;
        user.PhoneNumber = model.Phone;
        user.IsActive = model.IsActive;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded) return false;

        // Update Password if provided
        if (!string.IsNullOrEmpty(model.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _userManager.ResetPasswordAsync(user, token, model.Password);
        }

        // Update roles (multi-role supported)
        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToRemove = currentRoles.Except(model.SelectedRoles).ToList();
        var rolesToAdd = model.SelectedRoles.Except(currentRoles).ToList();

        if (rolesToRemove.Count > 0)
        {
            // Guard: don't let removing this user's admin-capable roles
            // leave the system with no administrator.
            if (!await _permissionService.WouldUserRetainAdminCapabilityAsync(user.Id, model.SelectedRoles))
            {
                return false;
            }

            await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        }

        if (rolesToAdd.Count > 0)
        {
            await _userManager.AddToRolesAsync(user, rolesToAdd);
        }

        _permissionCache.Invalidate();
        return true;
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        // Don't allow deleting the last user capable of administering the system
        if (await _permissionService.IsLastAdministrativeUserAsync(id))
        {
            return false;
        }

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
            _permissionCache.Invalidate();
        }
        return result.Succeeded;
    }

    public async Task<bool> ToggleUserStatusAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        if (user.IsActive && await _permissionService.IsLastAdministrativeUserAsync(id))
        {
            return false;
        }

        user.IsActive = !user.IsActive;
        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            _permissionCache.Invalidate();
        }
        return result.Succeeded;
    }

    public async Task<IEnumerable<SelectListItem>> GetRolesSelectListAsync()
    {
        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        return roles.Select(r => new SelectListItem
        {
            Value = r.Name,
            Text = r.Name
        });
    }

    public async Task<IEnumerable<SelectListItem>> GetActiveRolesSelectListAsync()
    {
        var roles = await _roleManager.Roles.Where(r => r.IsActive).OrderBy(r => r.Name).ToListAsync();
        return roles.Select(r => new SelectListItem
        {
            Value = r.Name,
            Text = r.Name
        });
    }
}
