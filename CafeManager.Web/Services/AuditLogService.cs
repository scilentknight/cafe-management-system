using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class AuditLogService : IAuditLogService
{
    private readonly ApplicationDbContext _context;
    public AuditLogService(ApplicationDbContext context) => _context = context;

    public async Task LogAsync(
        string? userId,
        string action,
        string entity,
        string? entityId = null,
        string? ipAddress = null,
        string? userAgent = null)
    {
        _context.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            IpAddress = ipAddress,
            UserAgent = userAgent?.Length > 300 ? userAgent[..300] : userAgent,
            Timestamp = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<AuditLogListViewModel>> GetLogsAsync(string? searchString, int page, int pageSize)
    {
        var query = _context.AuditLogs.Include(a => a.User).AsQueryable();
        if (!string.IsNullOrEmpty(searchString))
            query = query.Where(a => a.Action.Contains(searchString) || a.Entity.Contains(searchString));

        return await query
            .OrderByDescending(a => a.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AuditLogListViewModel
            {
                Id = a.Id,
                UserName = a.User != null ? $"{a.User.FirstName} {a.User.LastName}" : "System",
                Action = a.Action,
                Entity = a.Entity,
                EntityId = a.EntityId,
                Timestamp = a.Timestamp,
                IpAddress = a.IpAddress
            }).ToListAsync();
    }

    public async Task<int> GetTotalCountAsync(string? searchString)
    {
        var query = _context.AuditLogs.AsQueryable();
        if (!string.IsNullOrEmpty(searchString))
            query = query.Where(a => a.Action.Contains(searchString) || a.Entity.Contains(searchString));
        return await query.CountAsync();
    }
}
