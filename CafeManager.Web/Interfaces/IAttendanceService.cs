using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IAttendanceService
{
    Task<IEnumerable<AttendanceListViewModel>> GetAttendancesAsync(DateTime? date);
    Task<AttendanceFormViewModel> PrepareFormViewModelAsync(AttendanceFormViewModel? existing = null);
    Task<bool> RecordAttendanceAsync(AttendanceFormViewModel model);
}
