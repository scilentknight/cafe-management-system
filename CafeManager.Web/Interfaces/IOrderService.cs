using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderListViewModel>> GetOrdersAsync(string? searchString);
    Task<OrderDetailsViewModel?> GetOrderDetailsAsync(int id);
    Task<OrderEditViewModel?> GetOrderForEditAsync(int id);
    Task<bool> UpdateOrderAsync(OrderEditViewModel model);
    
    // For POS
    Task<PosViewModel> GetPosDataAsync();
    Task<string?> SubmitPosOrderAsync(PosSubmitOrderModel model, string userId);
}
