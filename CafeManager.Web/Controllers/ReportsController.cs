using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;

namespace CafeManager.Web.Controllers;

[Permission("Reports.View")]
public class ReportsController : Controller
{
    private readonly ISalesService _salesService;

    public ReportsController(ISalesService salesService)
    {
        _salesService = salesService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _salesService.GetSalesSummaryAsync();
        // Reuse the Sales view for reports
        return View("~/Views/Sales/Index.cshtml", model);
    }
}
