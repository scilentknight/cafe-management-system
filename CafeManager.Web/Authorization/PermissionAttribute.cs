using Microsoft.AspNetCore.Authorization;

namespace CafeManager.Web.Authorization;

/// <summary>
/// Restricts a controller/action to users who hold the given permission
/// (e.g. "Products.Edit"), resolved dynamically from the database via
/// UserRole -> Role -> RolePermission -> Permission. Replaces
/// [Authorize(Roles = "...")] as the authorization mechanism throughout the
/// app so access no longer depends on role names.
/// </summary>
public class PermissionAttribute : AuthorizeAttribute, IAuthorizationRequirementData
{
    public string Permission { get; }

    public PermissionAttribute(string permission)
    {
        Permission = permission;
    }

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return new PermissionRequirement(Permission);
    }
}
