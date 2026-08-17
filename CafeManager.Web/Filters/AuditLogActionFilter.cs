using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using CafeManager.Web.Interfaces;

namespace CafeManager.Web.Filters;

/// <summary>
/// Automatically records an audit log entry for every state-changing
/// (POST/PUT/PATCH/DELETE) controller action, so individual controllers
/// don't need to duplicate audit-logging calls. Login/Logout/Register are
/// logged explicitly by HomeController instead (with the correct user id,
/// which isn't yet available on HttpContext.User during the Login request
/// itself), so this filter skips HomeController and the AuditLog screen
/// itself to avoid noise/duplication.
/// </summary>
public class AuditLogActionFilter : IAsyncActionFilter
{
    private static readonly HashSet<string> MutatingMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "POST", "PUT", "PATCH", "DELETE"
    };

    private static readonly HashSet<string> SkippedControllers = new(StringComparer.OrdinalIgnoreCase)
    {
        "Home", "AuditLog"
    };

    private readonly IAuditLogService _auditLogService;

    public AuditLogActionFilter(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executedContext = await next();

        var request = context.HttpContext.Request;
        if (!MutatingMethods.Contains(request.Method))
        {
            return;
        }

        if (executedContext.Exception != null && !executedContext.ExceptionHandled)
        {
            return;
        }

        var controllerName = (context.ActionDescriptor as ControllerActionDescriptor)?.ControllerName
            ?? context.RouteData.Values["controller"]?.ToString()
            ?? "Unknown";

        if (SkippedControllers.Contains(controllerName))
        {
            return;
        }

        var actionName = (context.ActionDescriptor as ControllerActionDescriptor)?.ActionName
            ?? context.RouteData.Values["action"]?.ToString()
            ?? "Unknown";

        string? entityId = null;
        if (context.ActionArguments.TryGetValue("id", out var idValue) && idValue != null)
        {
            entityId = idValue.ToString();
        }

        var userId = context.HttpContext.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        await _auditLogService.LogAsync(
            userId: userId,
            action: actionName,
            entity: controllerName,
            entityId: entityId,
            ipAddress: context.HttpContext.Connection.RemoteIpAddress?.ToString(),
            userAgent: request.Headers.UserAgent.ToString());
    }
}
