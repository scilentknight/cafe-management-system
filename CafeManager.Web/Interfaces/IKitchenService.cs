using CafeManager.Web.ViewModels;
using CafeManager.Web.Enums;

namespace CafeManager.Web.Interfaces;

public interface IKitchenService
{
    Task<IEnumerable<KitchenOrderListViewModel>> GetActiveKitchenOrdersAsync();
    Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
}
