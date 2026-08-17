using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using CafeManager.Web.Enums;

namespace CafeManager.Web.ViewModels;

public class AttendanceListViewModel
{
    public int Id { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public TimeSpan? CheckIn { get; set; }
    public TimeSpan? CheckOut { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }
}

public class AttendanceFormViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Employee")]
    public int EmployeeId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [Display(Name = "Check-In Time")]
    public TimeSpan? CheckIn { get; set; }

    [Display(Name = "Check-Out Time")]
    public TimeSpan? CheckOut { get; set; }

    [Required]
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

    [StringLength(300)]
    public string? Notes { get; set; }

    public IEnumerable<SelectListItem>? AvailableEmployees { get; set; }
}
