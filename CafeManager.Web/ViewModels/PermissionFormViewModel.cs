using System.ComponentModel.DataAnnotations;

namespace CafeManager.Web.ViewModels;

public class PermissionFormViewModel
{
    [Required(ErrorMessage = "Permission name is required.")]
    [StringLength(
        100,
        ErrorMessage = "Permission name cannot exceed 100 characters.")]
    [Display(Name = "Permission Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(
        300,
        ErrorMessage = "Description cannot exceed 300 characters.")]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Module is required.")]
    [StringLength(100, ErrorMessage = "Module cannot exceed 100 characters.")]
    [Display(Name = "Module")]
    public string Module { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}