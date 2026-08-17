using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class SettingService : ISettingService
{
    private readonly ApplicationDbContext _context;
    public SettingService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<SettingViewModel>> GetAllSettingsAsync()
    {
        return await _context.Settings
            .OrderBy(s => s.Group)
            .ThenBy(s => s.Key)
            .Select(s => new SettingViewModel
            {
                Id = s.Id,
                Key = s.Key,
                Value = s.Value,
                Group = s.Group,
                Description = s.Description
            }).ToListAsync();
    }

    public async Task<bool> UpdateSettingAsync(SettingViewModel model)
    {
        var setting = await _context.Settings.FindAsync(model.Id);
        if (setting == null) return false;
        setting.Value = model.Value;
        setting.UpdatedAt = DateTime.UtcNow;
        return await _context.SaveChangesAsync() > 0;
    }
}
