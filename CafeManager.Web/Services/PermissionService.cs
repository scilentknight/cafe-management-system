using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using CafeManager.Web.Authorization;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class PermissionService : IPermissionService
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly IPermissionCache _permissionCache;

    /// <summary>
    /// The set of permissions that together make a role capable of
    /// administering users, roles, and permissions. Used to guarantee the
    /// system is never left without at least one role/user that can manage
    /// RBAC itself, regardless of that role's name.
    /// </summary>
    public static readonly string[] AdminCapabilityPermissions =
    {
        "Roles.Edit", "Roles.Delete", "Permissions.Edit", "Users.Edit"
    };

    public PermissionService(
        ApplicationDbContext context,
        IMemoryCache cache,
        IPermissionCache permissionCache)
    {
        _context = context;
        _cache = cache;
        _permissionCache = permissionCache;
    }

    // ==========================================
    // Get all permissions
    // ==========================================

    public async Task<IEnumerable<PermissionListViewModel>> GetPermissionsAsync(
        string? searchString = null)
    {
        var query = _context.Permissions
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.Trim();

            query = query.Where(p =>
                p.Name.Contains(searchString) ||
                p.Module.Contains(searchString) ||
                (p.Description != null &&
                 p.Description.Contains(searchString)));
        }

        var permissions = await query
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Name)
            .Select(p => new PermissionListViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Module = p.Module,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync();

        return permissions;
    }


    // ==========================================
    // Get permission by ID
    // ==========================================

    public async Task<PermissionFormViewModel?> GetPermissionByIdAsync(
        int id)
    {
        return await _context.Permissions
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PermissionFormViewModel
            {
                Name = p.Name,
                Description = p.Description,
                Module = p.Module,
                IsActive = p.IsActive
            })
            .FirstOrDefaultAsync();
    }


    // ==========================================
    // Create permission
    // ==========================================

    public async Task<bool> CreatePermissionAsync(
        PermissionFormViewModel model)
    {
        var name = model.Name.Trim();

        // Prevent duplicate permission names
        var exists = await _context.Permissions
            .AnyAsync(p => p.Name.ToLower() == name.ToLower());

        if (exists)
        {
            return false;
        }

        var permission = new Permission
        {
            Name = name,
            Description = string.IsNullOrWhiteSpace(model.Description)
                ? null
                : model.Description.Trim(),
            Module = model.Module.Trim(),
            IsActive = model.IsActive
        };

        _context.Permissions.Add(permission);

        var saved = await _context.SaveChangesAsync() > 0;
        if (saved)
        {
            _permissionCache.Invalidate();
        }

        return saved;
    }


    // ==========================================
    // Update permission
    // ==========================================

    public async Task<bool> UpdatePermissionAsync(
        int id,
        PermissionFormViewModel model)
    {
        var permission = await _context.Permissions
            .FirstOrDefaultAsync(p => p.Id == id);

        if (permission == null)
        {
            return false;
        }

        var name = model.Name.Trim();

        // Check whether another permission
        // already has the same name
        var duplicateExists = await _context.Permissions
            .AnyAsync(p =>
                p.Id != id &&
                p.Name.ToLower() == name.ToLower());

        if (duplicateExists)
        {
            return false;
        }

        // Guard: don't let editing a permission strip the last
        // administrative role of its admin capability.
        if (permission.IsActive && !model.IsActive &&
            AdminCapabilityPermissions.Contains(permission.Name))
        {
            var stillAdminCapable = await WouldAnyRoleRemainAdminCapableIfPermissionDeactivatedAsync(permission.Id);
            if (!stillAdminCapable)
            {
                return false;
            }
        }

        permission.Name = name;

        permission.Description =
            string.IsNullOrWhiteSpace(model.Description)
                ? null
                : model.Description.Trim();

        permission.Module = model.Module.Trim();
        permission.IsActive = model.IsActive;

        var saved = await _context.SaveChangesAsync() > 0;
        if (saved)
        {
            _permissionCache.Invalidate();
        }

        return saved;
    }


    // ==========================================
    // Soft delete permission
    // ==========================================

    public async Task<bool> DeletePermissionAsync(int id)
    {
        var permission = await _context.Permissions
            .FirstOrDefaultAsync(p => p.Id == id);

        if (permission == null)
        {
            return false;
        }

        if (AdminCapabilityPermissions.Contains(permission.Name))
        {
            var stillAdminCapable = await WouldAnyRoleRemainAdminCapableIfPermissionDeactivatedAsync(permission.Id);
            if (!stillAdminCapable)
            {
                return false;
            }
        }

        permission.IsDeleted = true;

        var saved = await _context.SaveChangesAsync() > 0;
        if (saved)
        {
            _permissionCache.Invalidate();
        }

        return saved;
    }

    public async Task<bool> TogglePermissionActiveAsync(int id)
    {
        var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Id == id);
        if (permission == null)
        {
            return false;
        }

        if (permission.IsActive && AdminCapabilityPermissions.Contains(permission.Name))
        {
            var stillAdminCapable = await WouldAnyRoleRemainAdminCapableIfPermissionDeactivatedAsync(permission.Id);
            if (!stillAdminCapable)
            {
                return false;
            }
        }

        permission.IsActive = !permission.IsActive;

        var saved = await _context.SaveChangesAsync() > 0;
        if (saved)
        {
            _permissionCache.Invalidate();
        }

        return saved;
    }

    public async Task<IEnumerable<string>> GetDistinctModulesAsync()
    {
        return await _context.Permissions
            .AsNoTracking()
            .Select(p => p.Module)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();
    }


    // ==========================================
    // Authorization
    // ==========================================

    public async Task<bool> HasPermissionAsync(string userId, string permission)
    {
        var permissions = await GetUserPermissionsAsync(userId);
        return permissions.Contains(permission);
    }

    public async Task<HashSet<string>> GetUserPermissionsAsync(string userId)
    {
        var cacheKey = $"user-permissions:{userId}";

        if (_cache.TryGetValue(cacheKey, out HashSet<string>? cached) && cached != null)
        {
            return cached;
        }

        var userIsActive = await _context.Users
            .Where(u => u.Id == userId)
            .Select(u => (bool?)u.IsActive)
            .FirstOrDefaultAsync();

        HashSet<string> permissions;

        if (userIsActive != true)
        {
            permissions = new HashSet<string>();
        }
        else
        {
            // Joined directly on userId (a scalar parameter) rather than
            // fetching role ids and filtering with .Contains() — SQL Server
            // 2014 doesn't support the OPENJSON translation EF Core 8 uses
            // for List<T>.Contains() over an in-memory collection.
            permissions = (await _context.UserRoles
                    .Where(ur => ur.UserId == userId)
                    .Join(_context.RolePermissions, ur => ur.RoleId, rp => rp.RoleId, (ur, rp) => rp)
                    .Where(rp => rp.Role.IsActive && rp.Permission.IsActive)
                    .Select(rp => rp.Permission.Name)
                    .Distinct()
                    .ToListAsync())
                    .ToHashSet();
        }

        _cache.Set(cacheKey, permissions, new MemoryCacheEntryOptions
        {
            ExpirationTokens = { _permissionCache.GetChangeToken() },
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        });

        return permissions;
    }


    // ==========================================
    // Role <-> Permission assignment
    // ==========================================

    public async Task<RolePermissionsViewModel?> GetRolePermissionMatrixAsync(string roleId)
    {
        var role = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roleId);
        if (role == null)
        {
            return null;
        }

        var assignedIds = await _context.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.PermissionId)
            .ToListAsync();

        var assignedSet = assignedIds.ToHashSet();

        var allPermissions = await _context.Permissions
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Name)
            .ToListAsync();

        var modules = allPermissions
            .GroupBy(p => p.Module)
            .Select(g => new PermissionModuleGroupViewModel
            {
                Module = g.Key,
                Permissions = g.Select(p => new PermissionCheckboxViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    IsChecked = assignedSet.Contains(p.Id)
                }).ToList()
            })
            .OrderBy(g => g.Module)
            .ToList();

        return new RolePermissionsViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name ?? string.Empty,
            Modules = modules
        };
    }

    public async Task<bool> AssignPermissionsToRoleAsync(string roleId, List<int> permissionIds)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == roleId);
        if (role == null)
        {
            return false;
        }

        if (await WouldRemoveLastAdministrativeRoleAsync(roleId, permissionIds))
        {
            return false;
        }

        var existing = _context.RolePermissions.Where(rp => rp.RoleId == roleId);
        _context.RolePermissions.RemoveRange(existing);

        foreach (var permissionId in permissionIds.Distinct())
        {
            _context.RolePermissions.Add(new RolePermission
            {
                RoleId = roleId,
                PermissionId = permissionId
            });
        }

        await _context.SaveChangesAsync();
        _permissionCache.Invalidate();

        return true;
    }


    // ==========================================
    // Admin safeguards
    // ==========================================

    // These helpers deliberately avoid `someList.Contains(x)` inside an EF
    // Core query — that pattern is translated via OPENJSON on SQL Server,
    // which isn't supported before SQL Server 2016. Roles/Permissions/
    // RolePermissions are small tables for a cafe-scale deployment, so we
    // fetch them once and do the set logic in memory instead.

    private async Task<List<string>> GetAdminCapableActiveRoleIdsAsync()
    {
        var rolePermissionNames = await _context.RolePermissions
            .Where(rp => rp.Role.IsActive && rp.Permission.IsActive)
            .Select(rp => new { rp.RoleId, rp.Permission.Name })
            .ToListAsync();

        return rolePermissionNames
            .GroupBy(x => x.RoleId)
            .Where(g => AdminCapabilityPermissions.All(p => g.Select(x => x.Name).Contains(p)))
            .Select(g => g.Key)
            .ToList();
    }

    public async Task<bool> IsLastAdministrativeRoleAsync(string roleId)
    {
        var adminRoleIds = await GetAdminCapableActiveRoleIdsAsync();
        return adminRoleIds.Count == 1 && adminRoleIds.Contains(roleId);
    }

    public async Task<bool> WouldRemoveLastAdministrativeRoleAsync(string roleId, List<int> newPermissionIds)
    {
        if (!await IsLastAdministrativeRoleAsync(roleId))
        {
            return false;
        }

        var activePermissions = await _context.Permissions
            .Where(p => p.IsActive)
            .Select(p => new { p.Id, p.Name })
            .ToListAsync();

        var newNames = activePermissions
            .Where(p => newPermissionIds.Contains(p.Id))
            .Select(p => p.Name)
            .ToList();

        return !AdminCapabilityPermissions.All(newNames.Contains);
    }

    private async Task<bool> WouldAnyRoleRemainAdminCapableIfPermissionDeactivatedAsync(int permissionId)
    {
        // A role's admin capability depends on holding all AdminCapabilityPermissions.
        // If this permission is one of them and about to be deactivated/deleted,
        // any role relying solely on it for that slot loses admin capability.
        // Recompute admin-capable roles pretending this permission is inactive.
        var rolePermissionNames = await _context.RolePermissions
            .Where(rp => rp.Role.IsActive && rp.Permission.IsActive && rp.PermissionId != permissionId)
            .Select(rp => new { rp.RoleId, rp.Permission.Name })
            .ToListAsync();

        return rolePermissionNames
            .GroupBy(x => x.RoleId)
            .Any(g => AdminCapabilityPermissions.All(p => g.Select(x => x.Name).Contains(p)));
    }

    public async Task<bool> IsLastAdministrativeUserAsync(string userId)
    {
        var adminRoleIds = await GetAdminCapableActiveRoleIdsAsync();
        if (adminRoleIds.Count == 0)
        {
            return false;
        }

        var activeUserIds = await _context.Users
            .Where(u => u.IsActive)
            .Select(u => u.Id)
            .ToListAsync();

        var allUserRoles = await _context.UserRoles
            .Select(ur => new { ur.UserId, ur.RoleId })
            .ToListAsync();

        var adminUserIds = allUserRoles
            .Where(ur => adminRoleIds.Contains(ur.RoleId) && activeUserIds.Contains(ur.UserId))
            .Select(ur => ur.UserId)
            .Distinct()
            .ToList();

        return adminUserIds.Count == 1 && adminUserIds.Contains(userId);
    }

    public async Task<bool> WouldUserRetainAdminCapabilityAsync(string userId, List<string> newRoleNames)
    {
        if (!await IsLastAdministrativeUserAsync(userId))
        {
            return true;
        }

        if (newRoleNames.Count == 0)
        {
            return false;
        }

        var activeRoles = await _context.Roles
            .Where(r => r.IsActive)
            .Select(r => new { r.Id, r.Name })
            .ToListAsync();

        var roleIds = activeRoles
            .Where(r => r.Name != null && newRoleNames.Contains(r.Name))
            .Select(r => r.Id)
            .ToList();

        if (roleIds.Count == 0)
        {
            return false;
        }

        var rolePermissionNames = await _context.RolePermissions
            .Where(rp => rp.Permission.IsActive)
            .Select(rp => new { rp.RoleId, rp.Permission.Name })
            .ToListAsync();

        var permissionNames = rolePermissionNames
            .Where(rp => roleIds.Contains(rp.RoleId))
            .Select(rp => rp.Name)
            .Distinct()
            .ToList();

        return AdminCapabilityPermissions.All(permissionNames.Contains);
    }
}
