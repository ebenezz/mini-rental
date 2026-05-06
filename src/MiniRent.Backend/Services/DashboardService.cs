using Microsoft.EntityFrameworkCore;
using MiniRent.Backend.Dtos.Dashboard;
using MiniRent.Backend.Services.Interfaces;
using MiniRent.Backend.Enums;
using MiniRent.Backend.Data;

namespace MiniRent.Backend.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endOfMonth = startOfMonth.AddMonths(1).AddTicks(-1);

        var properties = await _db.Properties.ToListAsync();
        
        // Monthly Revenue: Sum rent for all records that were active at some point THIS month
        var monthlyRevenue = await _db.RentalRecords
            .Where(r => r.Status != RentalStatus.Cancelled && 
                       r.StartDate <= endOfMonth && 
                       (r.EndDate == null || r.EndDate >= startOfMonth))
            .SumAsync(r => r.MonthlyRent);

        // Lifetime Revenue: Total accumulated monthly rent for all time
        // Note: For a more accurate "collected" revenue, we would track individual payments, 
        // but for this MVP, we sum all completed and active rental record rents.
        var lifetimeRevenue = await _db.RentalRecords
            .Where(r => r.Status != RentalStatus.Cancelled)
            .SumAsync(r => r.MonthlyRent);

        var newInquiries = await _db.RentalInquiries
            .CountAsync(i => i.CreatedAt >= startOfMonth && i.Status == InquiryStatus.New);

        // Recent activities
        var recentRentals = await _db.RentalRecords
            .Include(r => r.Property)
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .Select(r => new RecentActivityDto(
                "rental",
                $"Rental created for {r.Property.Title} — {r.TenantName}",
                r.CreatedAt))
            .ToListAsync();

        var recentInquiries = await _db.RentalInquiries
            .OrderByDescending(i => i.CreatedAt)
            .Take(5)
            .Select(i => new RecentActivityDto(
                "inquiry",
                $"New inquiry from {i.Name}",
                i.CreatedAt))
            .ToListAsync();

        var activities = recentRentals
            .Concat(recentInquiries)
            .OrderByDescending(a => a.OccurredAt)
            .Take(10)
            .ToList();

        return new DashboardDto(
            TotalProperties: properties.Count,
            AvailableProperties: properties.Count(p => p.Status == PropertyStatus.Available),
            RentedProperties: properties.Count(p => p.Status == PropertyStatus.Rented),
            ReservedProperties: properties.Count(p => p.Status == PropertyStatus.Reserved),
            MaintenanceProperties: properties.Count(p => p.Status == PropertyStatus.Maintenance),
            NewInquiriesThisMonth: newInquiries,
            TotalMonthlyRevenue: monthlyRevenue,
            TotalLifetimeRevenue: lifetimeRevenue,
            RecentActivities: activities
        );
    }
}


