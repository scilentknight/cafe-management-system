using CafeManager.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<CustomerListViewModel>> GetCustomersAsync(string? searchString);
    Task<CustomerFormViewModel?> GetCustomerByIdAsync(int id);
    Task<bool> CreateCustomerAsync(CustomerFormViewModel model);
    Task<bool> UpdateCustomerAsync(CustomerFormViewModel model);
    Task<bool> DeleteCustomerAsync(int id);
    Task<IEnumerable<SelectListItem>> GetCustomersSelectListAsync();
}
