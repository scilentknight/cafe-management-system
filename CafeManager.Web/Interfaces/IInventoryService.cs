using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IInventoryService
{
    Task<IEnumerable<InventoryListViewModel>> GetInventoryAsync(string? searchString);
    Task<InventoryFormViewModel?> GetInventoryByIdAsync(int id);
    Task<InventoryFormViewModel> PrepareFormViewModelAsync(InventoryFormViewModel? existing = null);
    Task<bool> CreateInventoryAsync(InventoryFormViewModel model);
    Task<bool> UpdateInventoryAsync(InventoryFormViewModel model);
    Task<bool> DeleteInventoryAsync(int id);
}
