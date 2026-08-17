using System.ComponentModel.DataAnnotations;

namespace CafeManager.Web.ViewModels;

public class RoleListViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UsersCount { get; set; }
}

public class RoleFormViewModel
{
    public string? Id { get; set; }

    [Required]
    [StringLength(256, MinimumLength = 3)]
    [Display(Name = "Role Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class PermissionCheckboxViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsChecked { get; set; }
}

public class PermissionModuleGroupViewModel
{
    public string Module { get; set; } = string.Empty;
    public List<PermissionCheckboxViewModel> Permissions { get; set; } = new();
}

public class RolePermissionsViewModel
{
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public List<PermissionModuleGroupViewModel> Modules { get; set; } = new();
}
