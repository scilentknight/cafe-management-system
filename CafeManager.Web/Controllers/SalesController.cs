using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;

namespace CafeManager.Web.Controllers;

[Permission("Sales.View")]
public class SalesController : Controller
{
    private readonly ISalesService _salesService;

    public SalesController(ISalesService salesService)
    {
        _salesService = salesService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _salesService.GetSalesSummaryAsync();
        return View(model);
    }
}
