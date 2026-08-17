using System.ComponentModel.DataAnnotations;
using CafeManager.Web.Enums;

namespace CafeManager.Web.ViewModels;

public class TableListViewModel
{
    public int Id { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public TableStatus Status { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; }
}

public class TableFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Table Number")]
    public string TableNumber { get; set; } = string.Empty;

    [Required]
    [Range(1, 50, ErrorMessage = "Capacity must be between 1 and 50.")]
    public int Capacity { get; set; }

    public TableStatus Status { get; set; } = TableStatus.Available;

    [StringLength(100)]
    public string? Location { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;
}
