using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class PosController : Controller
{
    private readonly IOrderService _orderService;

    public PosController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [Permission("Pos.Access")]
    public async Task<IActionResult> Index()
    {
        var model = await _orderService.GetPosDataAsync();
        // Since POS is a specialized view, we might use a different layout or stick to AdminLayout
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Permission("Pos.Submit")]
    public async Task<IActionResult> SubmitOrder([FromBody] PosSubmitOrderModel model)
    {
        if (model == null || !model.Items.Any())
        {
            return BadRequest(new { success = false, message = "Order is empty" });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var orderNumber = await _orderService.SubmitPosOrderAsync(model, userId);
        if (orderNumber != null)
        {
            return Ok(new { success = true, orderNumber = orderNumber });
        }

        return BadRequest(new { success = false, message = "Failed to process order" });
    }
}
