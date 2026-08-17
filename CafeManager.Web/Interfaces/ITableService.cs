using CafeManager.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.Interfaces;

public interface ITableService
{
    Task<IEnumerable<TableListViewModel>> GetTablesAsync(string? searchString);
    Task<TableFormViewModel?> GetTableByIdAsync(int id);
    Task<bool> CreateTableAsync(TableFormViewModel model);
    Task<bool> UpdateTableAsync(TableFormViewModel model);
    Task<bool> DeleteTableAsync(int id);
    Task<IEnumerable<SelectListItem>> GetTablesSelectListAsync();
}
