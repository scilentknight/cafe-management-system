using System;
using System.ComponentModel.DataAnnotations;

namespace CafeManager.Web.ViewModels;

public class FeedbackListViewModel
{
    public int Id { get; set; }
    public string? CustomerName { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsResolved { get; set; }
    public string? Response { get; set; }
}

public class FeedbackFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Customer (Optional)")]
    public int? CustomerId { get; set; }

    [Required]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; } = 5;

    [Required]
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Response { get; set; }

    [Display(Name = "Is Resolved")]
    public bool IsResolved { get; set; }
}
