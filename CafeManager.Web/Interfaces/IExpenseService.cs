using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseListViewModel>> GetExpensesAsync(string? searchString);
    Task<ExpenseFormViewModel?> GetExpenseByIdAsync(int id);
    Task<bool> CreateExpenseAsync(ExpenseFormViewModel model, string userId);
    Task<bool> UpdateExpenseAsync(ExpenseFormViewModel model);
    Task<bool> DeleteExpenseAsync(int id);
}
