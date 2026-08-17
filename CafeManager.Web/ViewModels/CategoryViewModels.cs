using System.ComponentModel.DataAnnotations;

namespace CafeManager.Web.ViewModels;

public class CategoryListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public int ProductsCount { get; set; }
}

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? Icon { get; set; }

    [Display(Name = "Sort Order")]
    public int SortOrder { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;
}
