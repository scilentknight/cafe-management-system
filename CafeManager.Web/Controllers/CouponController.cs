using Microsoft.AspNetCore.Mvc;
using CafeManager.Web.Authorization;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Controllers;

public class CouponController : Controller
{
    private readonly ICouponService _couponService;

    public CouponController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    [Permission("Coupons.View")]
    public async Task<IActionResult> Index(string searchString)
    {
        ViewData["CurrentFilter"] = searchString;
        var model = await _couponService.GetCouponsAsync(searchString);
        return View(model);
    }

    [Permission("Coupons.Create")]
    public IActionResult Create() => View(new CouponFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    [Permission("Coupons.Create")]
    public async Task<IActionResult> Create(CouponFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await _couponService.CreateCouponAsync(model))
            {
                TempData["SuccessMessage"] = "Coupon created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to create coupon. Code may already exist.");
        }
        return View(model);
    }

    [Permission("Coupons.Edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _couponService.GetCouponByIdAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Permission("Coupons.Edit")]
    public async Task<IActionResult> Edit(int id, CouponFormViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (ModelState.IsValid)
        {
            if (await _couponService.UpdateCouponAsync(model))
            {
                TempData["SuccessMessage"] = "Coupon updated.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Failed to update coupon.");
        }
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Permission("Coupons.Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _couponService.DeleteCouponAsync(id);
        TempData[result ? "SuccessMessage" : "ErrorMessage"] = result ? "Coupon deleted." : "Failed to delete coupon.";
        return RedirectToAction(nameof(Index));
    }
}
