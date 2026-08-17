using System.Threading.Tasks;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface ISalesService
{
    Task<SalesViewModel> GetSalesSummaryAsync();
}
