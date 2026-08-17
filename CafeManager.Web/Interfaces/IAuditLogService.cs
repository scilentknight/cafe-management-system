using System.Collections.Generic;
using System.Threading.Tasks;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IAuditLogService
{
    Task<IEnumerable<AuditLogListViewModel>> GetLogsAsync(string? searchString, int page, int pageSize);
    Task<int> GetTotalCountAsync(string? searchString);

    /// <summary>
    /// Records an audit entry. Never pass passwords or other credentials
    /// as part of entityId/action/entity.
    /// </summary>
    Task LogAsync(
        string? userId,
        string action,
        string entity,
        string? entityId = null,
        string? ipAddress = null,
        string? userAgent = null);
}
