using System.Collections.Generic;
using System.Threading.Tasks;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IFeedbackService
{
    Task<IEnumerable<FeedbackListViewModel>> GetFeedbacksAsync();
    Task<FeedbackFormViewModel?> GetFeedbackByIdAsync(int id);
    Task<bool> CreateFeedbackAsync(FeedbackFormViewModel model);
    Task<bool> UpdateFeedbackAsync(FeedbackFormViewModel model);
    Task<bool> DeleteFeedbackAsync(int id);
}
