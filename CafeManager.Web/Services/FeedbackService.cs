using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CafeManager.Web.Data;
using CafeManager.Web.Entities;
using CafeManager.Web.Interfaces;
using CafeManager.Web.ViewModels;

namespace CafeManager.Web.Services;

public class FeedbackService : IFeedbackService
{
    private readonly ApplicationDbContext _context;
    public FeedbackService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<FeedbackListViewModel>> GetFeedbacksAsync()
    {
        return await _context.Feedbacks
            .Include(f => f.Customer)
            .OrderByDescending(f => f.Date)
            .Select(f => new FeedbackListViewModel
            {
                Id = f.Id,
                CustomerName = f.Customer != null ? f.Customer.Name : "Anonymous",
                Rating = f.Rating,
                Comment = f.Comment,
                Date = f.Date,
                IsResolved = f.IsResolved,
                Response = f.Response
            }).ToListAsync();
    }

    public async Task<FeedbackFormViewModel?> GetFeedbackByIdAsync(int id)
    {
        var f = await _context.Feedbacks.FindAsync(id);
        if (f == null) return null;
        return new FeedbackFormViewModel
        {
            Id = f.Id,
            CustomerId = f.CustomerId,
            Rating = f.Rating,
            Comment = f.Comment,
            Response = f.Response,
            IsResolved = f.IsResolved
        };
    }

    public async Task<bool> CreateFeedbackAsync(FeedbackFormViewModel model)
    {
        _context.Feedbacks.Add(new Feedback
        {
            CustomerId = model.CustomerId,
            Rating = model.Rating,
            Comment = model.Comment,
            Date = DateTime.UtcNow
        });
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateFeedbackAsync(FeedbackFormViewModel model)
    {
        var f = await _context.Feedbacks.FindAsync(model.Id);
        if (f == null) return false;
        f.Rating = model.Rating;
        f.Comment = model.Comment;
        f.Response = model.Response;
        f.IsResolved = model.IsResolved;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteFeedbackAsync(int id)
    {
        var f = await _context.Feedbacks.FindAsync(id);
        if (f == null) return false;
        f.IsDeleted = true;
        return await _context.SaveChangesAsync() > 0;
    }
}
