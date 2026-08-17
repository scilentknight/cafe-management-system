using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IPermissionService
{
    Task<IEnumerable<PermissionListViewModel>> GetPermissionsAsync(
        string? searchString = null);

    Task<PermissionFormViewModel?> GetPermissionByIdAsync(int id);

    Task<bool> CreatePermissionAsync(PermissionFormViewModel model);

    Task<bool> UpdatePermissionAsync(
        int id,
        PermissionFormViewModel model);

    Task<bool> DeletePermissionAsync(int id);

    Task<bool> TogglePermissionActiveAsync(int id);

    Task<IEnumerable<string>> GetDistinctModulesAsync();

    // ── Authorization ──────────────────────────────────────────

    /// <summary>
    /// True if the given user is active and holds the given permission
    /// through any of their active roles.
    /// </summary>
    Task<bool> HasPermissionAsync(string userId, string permission);

    /// <summary>
    /// The merged set of permission names the user holds across all of
    /// their active roles. Used to drive permission-aware navigation.
    /// </summary>
    Task<HashSet<string>> GetUserPermissionsAsync(string userId);

    // ── Role/Permission assignment ─────────────────────────────

    Task<RolePermissionsViewModel?> GetRolePermissionMatrixAsync(string roleId);

    Task<bool> AssignPermissionsToRoleAsync(string roleId, List<int> permissionIds);

    // ── Admin safeguards ────────────────────────────────────────

    /// <summary>
    /// True if this is the only active role in the system that carries the
    /// full administrative permission set (Roles.Edit, Roles.Delete,
    /// Permissions.Edit, Users.Edit). Deleting, deactivating, or stripping
    /// permissions from this role would leave the system with no way to
    /// administer users/roles/permissions.
    /// </summary>
    Task<bool> IsLastAdministrativeRoleAsync(string roleId);

    /// <summary>
    /// True if applying newPermissionIds to roleId would remove the last
    /// administrative role's admin capability.
    /// </summary>
    Task<bool> WouldRemoveLastAdministrativeRoleAsync(string roleId, List<int> newPermissionIds);

    /// <summary>
    /// True if this is the only active user in the system assigned to an
    /// administrative role.
    /// </summary>
    Task<bool> IsLastAdministrativeUserAsync(string userId);

    /// <summary>
    /// True if, after changing this user's roles to newRoleNames, the
    /// system would still have at least one active user capable of
    /// administering users/roles/permissions. Always true when this user
    /// isn't currently the last administrative user.
    /// </summary>
    Task<bool> WouldUserRetainAdminCapabilityAsync(string userId, List<string> newRoleNames);
}
