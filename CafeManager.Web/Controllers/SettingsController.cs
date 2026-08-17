using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class SettingsController : Controller
{
    private readonly ISettingService _settingService;

    public SettingsController(ISettingService settingService)
    {
        _settingService = settingService;
    }

    [Permission("Settings.View")]
    public async Task<IActionResult> Index()
    {
        var model = await _settingService.GetAllSettingsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Permission("Settings.Edit")]
    public async Task<IActionResult> Update(SettingViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _settingService.UpdateSettingAsync(model);
            TempData["SuccessMessage"] = $"Setting '{model.Key}' updated.";
        }
        return RedirectToAction(nameof(Index));
    }
}
