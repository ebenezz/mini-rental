using Microsoft.EntityFrameworkCore;
using MiniRent.Backend.Data;
using MiniRent.Backend.Dtos.Feedback;
using MiniRent.Backend.Models;
using MiniRent.Backend.Services.Interfaces;

namespace MiniRent.Backend.Services;

public class FeedbackService : IFeedbackService
{
    private readonly AppDbContext _context;

    public FeedbackService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FeedbackDto> AddFeedbackAsync(Guid tenantId, CreateFeedbackDto dto)
    {
        // Check if tenant has a rental record for this property
        var hasRented = await _context.RentalRecords
            .AnyAsync(r => r.PropertyId == dto.PropertyId && r.TenantId == tenantId);

        if (!hasRented)
        {
            throw new UnauthorizedAccessException("Only tenants who have rented this property can leave feedback.");
        }

        var feedback = new PropertyFeedback
        {
            TenantId = tenantId,
            PropertyId = dto.PropertyId,
            Rating = dto.Rating,
            Comment = dto.Comment
        };

        _context.PropertyFeedbacks.Add(feedback);
        await _context.SaveChangesAsync();

        return await GetFeedbackByIdAsync(feedback.Id);
    }

    public async Task<IEnumerable<FeedbackDto>> GetPropertyFeedbacksAsync(Guid propertyId)
    {
        return await _context.PropertyFeedbacks
            .Include(f => f.Tenant)
            .Include(f => f.Property)
            .Where(f => f.PropertyId == propertyId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => MapToDto(f))
            .ToListAsync();
    }

    public async Task<IEnumerable<FeedbackDto>> GetMyFeedbacksAsync(Guid tenantId)
    {
        return await _context.PropertyFeedbacks
            .Include(f => f.Property)
            .Where(f => f.TenantId == tenantId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => MapToDto(f))
            .ToListAsync();
    }

    private async Task<FeedbackDto> GetFeedbackByIdAsync(Guid id)
    {
        var f = await _context.PropertyFeedbacks
            .Include(f => f.Tenant)
            .Include(f => f.Property)
            .FirstOrDefaultAsync(f => f.Id == id);
            
        return f != null ? MapToDto(f) : null!;
    }

    private static FeedbackDto MapToDto(PropertyFeedback f) => new()
    {
        Id = f.Id,
        PropertyId = f.PropertyId,
        PropertyTitle = f.Property?.Title ?? "Unknown",
        TenantName = f.Tenant?.FullName ?? "Anonymous",
        Rating = f.Rating,
        Comment = f.Comment,
        CreatedAt = f.CreatedAt
    };
}
