using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductListViewModel>> GetProductsAsync(string? searchString, int? categoryId)
    {
        var query = _context.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(p => p.Name.Contains(searchString) || 
                                     (p.Description != null && p.Description.Contains(searchString)));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        query = query.OrderBy(p => p.Category.SortOrder).ThenBy(p => p.Name);

        var products = await query.ToListAsync();

        return products.Select(p => new ProductListViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            CategoryName = p.Category.Name,
            IsAvailable = p.IsAvailable
        });
    }

    public async Task<ProductFormViewModel?> GetProductByIdAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return null;

        return new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            IsAvailable = product.IsAvailable,
            PreparationTime = product.PreparationTime
        };
    }

    public async Task<bool> CreateProductAsync(ProductFormViewModel model)
    {
        var product = new Product
        {
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            ImageUrl = model.ImageUrl,
            CategoryId = model.CategoryId,
            IsAvailable = model.IsAvailable,
            PreparationTime = model.PreparationTime
        };

        _context.Products.Add(product);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> UpdateProductAsync(ProductFormViewModel model)
    {
        var product = await _context.Products.FindAsync(model.Id);
        if (product == null) return false;

        product.Name = model.Name;
        product.Description = model.Description;
        product.Price = model.Price;
        product.ImageUrl = model.ImageUrl;
        product.CategoryId = model.CategoryId;
        product.IsAvailable = model.IsAvailable;
        product.PreparationTime = model.PreparationTime;

        _context.Products.Update(product);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        product.IsDeleted = true; // Soft delete
        _context.Products.Update(product);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
