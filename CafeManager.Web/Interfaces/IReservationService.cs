using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Interfaces;

public interface IReservationService
{
    Task<IEnumerable<ReservationListViewModel>> GetReservationsAsync(string? searchString);
    Task<ReservationFormViewModel?> GetReservationByIdAsync(int id);
    Task<bool> CreateReservationAsync(ReservationFormViewModel model);
    Task<bool> UpdateReservationAsync(ReservationFormViewModel model);
    Task<bool> DeleteReservationAsync(int id);
}
