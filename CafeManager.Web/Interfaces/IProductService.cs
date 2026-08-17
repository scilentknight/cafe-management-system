using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductListViewModel>> GetProductsAsync(string? searchString, int? categoryId);
    Task<ProductFormViewModel?> GetProductByIdAsync(int id);
    Task<bool> CreateProductAsync(ProductFormViewModel model);
    Task<bool> UpdateProductAsync(ProductFormViewModel model);
    Task<bool> DeleteProductAsync(int id);
}
