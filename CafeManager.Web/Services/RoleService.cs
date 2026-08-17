using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Authorization;
using CafeManager.Web.Entities;
using CafeManager.Web.Helpers;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class RoleService : IRoleService
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPermissionService _permissionService;
    private readonly IPermissionCache _permissionCache;

    public RoleService(
        RoleManager<ApplicationRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IPermissionService permissionService,
        IPermissionCache permissionCache)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _permissionService = permissionService;
        _permissionCache = permissionCache;
    }

    public async Task<PaginatedList<RoleListViewModel>> GetRolesAsync(string searchString, int pageIndex, int pageSize)
    {
        var query = _roleManager.Roles.AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(r => r.Name != null && r.Name.Contains(searchString));
        }

        query = query.OrderBy(r => r.Name);

        var count = await query.CountAsync();
        var roles = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

        var viewModels = new List<RoleListViewModel>();
        foreach (var role in roles)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
            viewModels.Add(new RoleListViewModel
            {
                Id = role.Id,
                Name = role.Name!,
                Description = role.Description,
                IsActive = role.IsActive,
                UsersCount = usersInRole.Count
            });
        }

        return new PaginatedList<RoleListViewModel>(viewModels, count, pageIndex, pageSize);
    }

    public async Task<RoleFormViewModel?> GetRoleByIdAsync(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return null;

        return new RoleFormViewModel
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            IsActive = role.IsActive
        };
    }

    public async Task<bool> CreateRoleAsync(RoleFormViewModel model)
    {
        var roleExists = await _roleManager.RoleExistsAsync(model.Name);
        if (roleExists) return false;

        var role = new ApplicationRole
        {
            Name = model.Name,
            Description = model.Description,
            IsActive = model.IsActive
        };
        var result = await _roleManager.CreateAsync(role);
        return result.Succeeded;
    }

    public async Task<bool> UpdateRoleAsync(RoleFormViewModel model)
    {
        var role = await _roleManager.FindByIdAsync(model.Id!);
        if (role == null) return false;

        // Guard: don't let renaming/deactivating strip the system of its
        // last role capable of administering users/roles/permissions.
        if (!model.IsActive && role.IsActive &&
            await _permissionService.IsLastAdministrativeRoleAsync(role.Id))
        {
            return false;
        }

        role.Name = model.Name;
        role.Description = model.Description;
        role.IsActive = model.IsActive;

        var result = await _roleManager.UpdateAsync(role);
        if (result.Succeeded)
        {
            _permissionCache.Invalidate();
        }
        return result.Succeeded;
    }

    public async Task<bool> DeleteRoleAsync(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return false;

        // Prevent deleting if users exist
        var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
        if (usersInRole.Any()) return false;

        // Prevent deleting the last role capable of administering the system
        if (await _permissionService.IsLastAdministrativeRoleAsync(role.Id))
        {
            return false;
        }

        var result = await _roleManager.DeleteAsync(role);
        if (result.Succeeded)
        {
            _permissionCache.Invalidate();
        }
        return result.Succeeded;
    }

    public async Task<bool> ToggleRoleActiveAsync(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return false;

        if (role.IsActive && await _permissionService.IsLastAdministrativeRoleAsync(role.Id))
        {
            return false;
        }

        role.IsActive = !role.IsActive;
        var result = await _roleManager.UpdateAsync(role);
        if (result.Succeeded)
        {
            _permissionCache.Invalidate();
        }
        return result.Succeeded;
    }
}
