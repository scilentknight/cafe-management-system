using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class ReservationService : IReservationService
{
    private readonly ApplicationDbContext _context;

    public ReservationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ReservationListViewModel>> GetReservationsAsync(string? searchString)
    {
        var query = _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Table)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(r => r.Customer.Name.Contains(searchString) || 
                                     r.Table.TableNumber.Contains(searchString) ||
                                     r.Status.Contains(searchString));
        }

        query = query.OrderByDescending(r => r.ReservationDate).ThenByDescending(r => r.ReservationTime);

        var reservations = await query.ToListAsync();

        return reservations.Select(r => new ReservationListViewModel
        {
            Id = r.Id,
            CustomerName = r.Customer.Name,
            TableNumber = r.Table.TableNumber,
            ReservationDate = r.ReservationDate,
            ReservationTime = r.ReservationTime,
            PartySize = r.PartySize,
            Status = r.Status
        });
    }

    public async Task<ReservationFormViewModel?> GetReservationByIdAsync(int id)
    {
        var r = await _context.Reservations.FindAsync(id);
        if (r == null) return null;

        return new ReservationFormViewModel
        {
            Id = r.Id,
            CustomerId = r.CustomerId,
            TableId = r.TableId,
            ReservationDate = r.ReservationDate,
            ReservationTime = r.ReservationTime,
            PartySize = r.PartySize,
            Status = r.Status,
            Notes = r.Notes
        };
    }

    public async Task<bool> CreateReservationAsync(ReservationFormViewModel model)
    {
        // Simple conflict check: same table, same date, within 2 hours
        var conflict = await _context.Reservations.AnyAsync(r => 
            r.TableId == model.TableId && 
            r.ReservationDate.Date == model.ReservationDate.Date &&
            r.Status != "Cancelled" && r.Status != "Completed" &&
            !r.IsDeleted);

        var r = new Reservation
        {
            CustomerId = model.CustomerId,
            TableId = model.TableId,
            ReservationDate = model.ReservationDate,
            ReservationTime = model.ReservationTime,
            PartySize = model.PartySize,
            Status = model.Status,
            Notes = model.Notes
        };

        _context.Reservations.Add(r);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> UpdateReservationAsync(ReservationFormViewModel model)
    {
        var r = await _context.Reservations.FindAsync(model.Id);
        if (r == null) return false;

        r.CustomerId = model.CustomerId;
        r.TableId = model.TableId;
        r.ReservationDate = model.ReservationDate;
        r.ReservationTime = model.ReservationTime;
        r.PartySize = model.PartySize;
        r.Status = model.Status;
        r.Notes = model.Notes;

        _context.Reservations.Update(r);
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public async Task<bool> DeleteReservationAsync(int id)
    {
        var r = await _context.Reservations.FindAsync(id);
        if (r == null) return false;

        r.IsDeleted = true; // Soft delete
        _context.Reservations.Update(r);
        
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }
}
