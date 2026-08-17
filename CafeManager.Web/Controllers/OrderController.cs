using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class OrderController : Controller
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [Permission("Orders.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _orderService.GetOrdersAsync(searchString);
        return View(model);
    }

    [Permission("Orders.View")]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _orderService.GetOrderDetailsAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [Permission("Orders.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _orderService.GetOrderForEditAsync(id);
        if (model == null) return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Orders.Edit")]
    public async Task<IActionResult> Edit(int id, OrderEditViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var result = await _orderService.UpdateOrderAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Order updated successfully.";
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
            ModelState.AddModelError("", "Failed to update order.");
        }
        return View(model);
    }
}
