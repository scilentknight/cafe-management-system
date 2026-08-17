using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeListViewModel>> GetEmployeesAsync(string? searchString);
    Task<EmployeeFormViewModel?> GetEmployeeByIdAsync(int id);
    Task<EmployeeFormViewModel> PrepareFormViewModelAsync(EmployeeFormViewModel? existing = null);
    Task<bool> CreateEmployeeAsync(EmployeeFormViewModel model);
    Task<bool> UpdateEmployeeAsync(EmployeeFormViewModel model);
    Task<bool> DeleteEmployeeAsync(int id);
}
