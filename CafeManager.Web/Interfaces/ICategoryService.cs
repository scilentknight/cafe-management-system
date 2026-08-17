using CafeManager.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeManager.Web.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryListViewModel>> GetCategoriesAsync(string? searchString);
    Task<CategoryFormViewModel?> GetCategoryByIdAsync(int id);
    Task<bool> CreateCategoryAsync(CategoryFormViewModel model);
    Task<bool> UpdateCategoryAsync(CategoryFormViewModel model);
    Task<bool> DeleteCategoryAsync(int id);
    Task<IEnumerable<SelectListItem>> GetCategoriesSelectListAsync();
}
