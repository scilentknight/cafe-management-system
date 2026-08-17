using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    [Permission("Products.View")]
    public async Task<IActionResult> Index(string searchString, int? categoryId)
    {
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentCategory"] = categoryId;
        ViewBag.Categories = await _categoryService.GetCategoriesSelectListAsync();

        var model = await _productService.GetProductsAsync(searchString, categoryId);
        return View(model);
    }

    [Permission("Products.Create")]
    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel
        {
            AvailableCategories = await _categoryService.GetCategoriesSelectListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Products.Create")]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _productService.CreateProductAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Product created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to create product.");
        }

        model.AvailableCategories = await _categoryService.GetCategoriesSelectListAsync();
        return View(model);
    }

    [Permission("Products.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _productService.GetProductByIdAsync(id);
        if (model == null) return NotFound();

        model.AvailableCategories = await _categoryService.GetCategoriesSelectListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Products.Edit")]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _productService.UpdateProductAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Product updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update product.");
        }

        model.AvailableCategories = await _categoryService.GetCategoriesSelectListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Products.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteProductAsync(id);
        if (result)
            TempData["SuccessMessage"] = "Product deleted successfully.";
        else
            TempData["ErrorMessage"] = "Failed to delete product.";

        return RedirectToAction(nameof(Index));
    }
}
