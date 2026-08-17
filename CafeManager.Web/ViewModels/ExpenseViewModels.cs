using System.ComponentModel.DataAnnotations;
using CafeManager.Web.Enums;

namespace CafeManager.Web.ViewModels;

public class ExpenseListViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public ExpenseCategory Category { get; set; }
    public DateTime Date { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
}

public class ExpenseFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 1000000)]
    public decimal Amount { get; set; }

    [Required]
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Miscellaneous;

    [Required]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [StringLength(500)]
    public string? Description { get; set; }
}
