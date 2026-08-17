using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;

namespace CafeManager.Web.Controllers;

[Permission("Analytics.View")]
public class AnalyticsController : Controller
{
    private readonly ISalesService _salesService;

    public AnalyticsController(ISalesService salesService)
    {
        _salesService = salesService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _salesService.GetSalesSummaryAsync();
        // Reuse the Sales view since analytics shows the same data
        return View("~/Views/Sales/Index.cshtml", model);
    }
}
