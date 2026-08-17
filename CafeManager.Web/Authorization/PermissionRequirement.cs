using Microsoft.AspNetCore.Authorization;

namespace CafeManager.Web.Authorization;

/// <summary>
/// An authorization requirement satisfied when the current user holds the
/// given permission name through any of their active roles.
/// </summary>
public class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}
