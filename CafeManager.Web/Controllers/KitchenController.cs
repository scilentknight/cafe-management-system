using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Enums;
using CafeManager.Web.Interfaces;

namespace CafeManager.Web.Controllers;

public class KitchenController : Controller
{
    private readonly IKitchenService _kitchenService;

    public KitchenController(IKitchenService kitchenService)
    {
        _kitchenService = kitchenService;
    }

    [Permission("Kitchen.View")]
    public async Task<IActionResult> Index()
    {
        var model = await _kitchenService.GetActiveKitchenOrdersAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Kitchen.Edit")]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var result = await _kitchenService.UpdateOrderStatusAsync(id, status);
        if (result)
            TempData["SuccessMessage"] = "Order status updated.";
        else
            TempData["ErrorMessage"] = "Failed to update order status.";

        return RedirectToAction(nameof(Index));
    }
}
