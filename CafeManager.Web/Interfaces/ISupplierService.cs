using CafeManager.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.Interfaces;

public interface ISupplierService
{
    Task<IEnumerable<SupplierListViewModel>> GetSuppliersAsync(string? searchString);
    Task<SupplierFormViewModel?> GetSupplierByIdAsync(int id);
    Task<bool> CreateSupplierAsync(SupplierFormViewModel model);
    Task<bool> UpdateSupplierAsync(SupplierFormViewModel model);
    Task<bool> DeleteSupplierAsync(int id);
    Task<IEnumerable<SelectListItem>> GetSuppliersSelectListAsync();
}
