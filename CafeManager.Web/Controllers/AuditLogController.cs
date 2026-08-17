using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;

namespace CafeManager.Web.Controllers;

[Permission("AuditLogs.View")]
public class AuditLogController : Controller
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    public async Task<IActionResult> Index(string? searchString, int page = 1)
    {
        const int pageSize = 25;
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentPage"] = page;
        ViewData["TotalCount"] = await _auditLogService.GetTotalCountAsync(searchString);
        ViewData["PageSize"] = pageSize;
        var model = await _auditLogService.GetLogsAsync(searchString, page, pageSize);
        return View(model);
    }
}
