using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.ViewModels;

public class ReservationListViewModel
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string TableNumber { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    public TimeSpan ReservationTime { get; set; }
    public int PartySize { get; set; }
    public string Status { get; set; } = "Pending";
}

public class ReservationFormViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Customer")]
    public int CustomerId { get; set; }

    [Required]
    [Display(Name = "Table")]
    public int TableId { get; set; }

    [Required]
    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateTime ReservationDate { get; set; } = DateTime.Today;

    [Required]
    [Display(Name = "Time")]
    [DataType(DataType.Time)]
    public TimeSpan ReservationTime { get; set; } = new TimeSpan(12, 0, 0);

    [Required]
    [Range(1, 50)]
    [Display(Name = "Party Size")]
    public int PartySize { get; set; } = 2;

    [Required]
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, Completed

    [StringLength(500)]
    public string? Notes { get; set; }

    // Dropdowns
    public IEnumerable<SelectListItem>? AvailableCustomers { get; set; }
    public IEnumerable<SelectListItem>? AvailableTables { get; set; }
    
    public IEnumerable<SelectListItem> StatusOptions => new List<SelectListItem>
    {
        new SelectListItem { Value = "Pending", Text = "Pending" },
        new SelectListItem { Value = "Confirmed", Text = "Confirmed" },
        new SelectListItem { Value = "Cancelled", Text = "Cancelled" },
        new SelectListItem { Value = "Completed", Text = "Completed" }
    };
}
