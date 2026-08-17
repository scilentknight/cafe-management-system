using System.Collections.Generic;
using System.Threading.Tasks;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface ICouponService
{
    Task<IEnumerable<CouponListViewModel>> GetCouponsAsync(string? searchString);
    Task<CouponFormViewModel?> GetCouponByIdAsync(int id);
    Task<bool> CreateCouponAsync(CouponFormViewModel model);
    Task<bool> UpdateCouponAsync(CouponFormViewModel model);
    Task<bool> DeleteCouponAsync(int id);
}
