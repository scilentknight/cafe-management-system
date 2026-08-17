using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryListViewModel>> GetCategoriesAsync(string? searchString)
    {
        var query = _context.Categories.Include(c => c.Products).AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(c => c.Name.Contains(searchString) || 
                                     (c.Description != null && c.Description.Contains(searchString)));
        }

        query = query.OrderBy(c => c.SortOrder).ThenBy(c => c.Name);

        var categories = await query.ToListAsync();

        return categories.Select(c => new CategoryListViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            Icon = c.Icon,
            SortOrder = c.SortOrder,
            IsActive = c.IsActive,
            ProductsCount = c.Products.Count
        });
    }

    public async Task<CategoryFormViewModel?> GetCategoryByIdAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return null;

        return new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            Icon = category.Icon,
            SortOrder = category.SortOrder,
            IsActive = category.IsActive
        };
    }

    public async Task<bool> CreateCategoryAsync(CategoryFormViewModel model)
    {
        var category = new Category
        {
            Name = model.Name,
            Description = model.Description,
            Icon = model.Icon,
            SortOrder = model.SortOrder,
            IsActive = model.IsActive
        };

        _context.Categories.Add(category);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> UpdateCategoryAsync(CategoryFormViewModel model)
    {
        var category = await _context.Categories.FindAsync(model.Id);
        if (category == null) return false;

        category.Name = model.Name;
        category.Description = model.Description;
        category.Icon = model.Icon;
        category.SortOrder = model.SortOrder;
        category.IsActive = model.IsActive;

        _context.Categories.Update(category);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return false;

        if (category.Products.Any())
        {
            // Soft delete or just return false because it's referenced
            return false;
        }

        category.IsDeleted = true; // Soft delete
        _context.Categories.Update(category);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<IEnumerable<SelectListItem>> GetCategoriesSelectListAsync()
    {
        var categories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        return categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        });
    }
}
