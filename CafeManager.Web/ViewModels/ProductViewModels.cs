using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.ViewModels;

public class ProductListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    [Range(0, 1000000, ErrorMessage = "Price must be a positive value.")]
    public decimal Price { get; set; }

    [Display(Name = "Image URL")]
    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Display(Name = "Is Available")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Preparation Time")]
    [StringLength(50)]
    public string? PreparationTime { get; set; }

    public IEnumerable<SelectListItem>? AvailableCategories { get; set; }
}
