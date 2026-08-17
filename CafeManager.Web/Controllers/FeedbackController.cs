using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class FeedbackController : Controller
{
    private readonly IFeedbackService _feedbackService;

    public FeedbackController(IFeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }

    [Permission("Feedback.View")]
    public async Task<IActionResult> Index()
    {
        var model = await _feedbackService.GetFeedbacksAsync();
        return View(model);
    }

    [Permission("Feedback.Create")]
    public IActionResult Create() => View(new FeedbackFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    [Permission("Feedback.Create")]
    public async Task<IActionResult> Create(FeedbackFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await _feedbackService.CreateFeedbackAsync(model))
            {
                TempData["SuccessMessage"] = "Feedback recorded.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to record feedback.");
        }
        return View(model);
    }

    [Permission("Feedback.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _feedbackService.GetFeedbackByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Permission("Feedback.Edit")]
    public async Task<IActionResult> Edit(int id, FeedbackFormViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (ModelState.IsValid)
        {
            if (await _feedbackService.UpdateFeedbackAsync(model))
            {
                TempData["SuccessMessage"] = "Feedback updated.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update feedback.");
        }
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Permission("Feedback.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _feedbackService.DeleteFeedbackAsync(id);
        TempData[result ? "SuccessMessage" : "ErrorMessage"] = result ? "Feedback deleted." : "Failed to delete feedback.";
        return RedirectToAction(nameof(Index));
    }
}
