using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class CouponService : ICouponService
{
    private readonly ApplicationDbContext _context;
    public CouponService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<CouponListViewModel>> GetCouponsAsync(string? searchString)
    {
        var query = _context.Coupons.AsQueryable();
        if (!string.IsNullOrEmpty(searchString))
            query = query.Where(c => c.Code.Contains(searchString));

        return await query.OrderByDescending(c => c.CreatedAt)
            .Select(c => new CouponListViewModel
            {
                Id = c.Id,
                Code = c.Code,
                DiscountType = c.DiscountType,
                DiscountValue = c.DiscountValue,
                ValidFrom = c.ValidFrom,
                ValidTo = c.ValidTo,
                IsActive = c.IsActive,
                UsedCount = c.UsedCount,
                UsageLimit = c.UsageLimit
            }).ToListAsync();
    }

    public async Task<CouponFormViewModel?> GetCouponByIdAsync(int id)
    {
        var c = await _context.Coupons.FindAsync(id);
        if (c == null) return null;
        return new CouponFormViewModel
        {
            Id = c.Id,
            Code = c.Code,
            DiscountType = c.DiscountType,
            DiscountValue = c.DiscountValue,
            MinOrderAmount = c.MinOrderAmount,
            MaxDiscount = c.MaxDiscount,
            ValidFrom = c.ValidFrom,
            ValidTo = c.ValidTo,
            UsageLimit = c.UsageLimit,
            IsActive = c.IsActive
        };
    }

    public async Task<bool> CreateCouponAsync(CouponFormViewModel model)
    {
        _context.Coupons.Add(new Coupon
        {
            Code = model.Code.ToUpperInvariant(),
            DiscountType = model.DiscountType,
            DiscountValue = model.DiscountValue,
            MinOrderAmount = model.MinOrderAmount,
            MaxDiscount = model.MaxDiscount,
            ValidFrom = model.ValidFrom,
            ValidTo = model.ValidTo,
            UsageLimit = model.UsageLimit,
            IsActive = model.IsActive
        });
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateCouponAsync(CouponFormViewModel model)
    {
        var c = await _context.Coupons.FindAsync(model.Id);
        if (c == null) return false;
        c.Code = model.Code.ToUpperInvariant();
        c.DiscountType = model.DiscountType;
        c.DiscountValue = model.DiscountValue;
        c.MinOrderAmount = model.MinOrderAmount;
        c.MaxDiscount = model.MaxDiscount;
        c.ValidFrom = model.ValidFrom;
        c.ValidTo = model.ValidTo;
        c.UsageLimit = model.UsageLimit;
        c.IsActive = model.IsActive;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteCouponAsync(int id)
    {
        var c = await _context.Coupons.FindAsync(id);
        if (c == null) return false;
        c.IsDeleted = true;
        return await _context.SaveChangesAsync() > 0;
    }
}
