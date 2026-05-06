using Microsoft.EntityFrameworkCore;
using MiniRent.Backend.Data;
using MiniRent.Backend.Dtos.Search;
using MiniRent.Backend.Services.Interfaces;

namespace MiniRent.Backend.Services;

public class SearchService : ISearchService
{
    private readonly AppDbContext _db;

    public SearchService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<GlobalSearchResultDto>> GlobalSearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return Enumerable.Empty<GlobalSearchResultDto>();

        var q = query.ToLower();

        // Search Properties
        var properties = await _db.Properties
            .Where(p => !p.IsDeleted && (p.Title.ToLower().Contains(q) || p.Address.ToLower().Contains(q)))
            .OrderByDescending(p => p.CreatedAt)
            .Take(10)
            .Select(p => new GlobalSearchResultDto(
                p.Id,
                "Property",
                p.Title,
                p.Address,
                $"Rent: ${p.MonthlyRent} | Status: {p.Status}",
                p.CreatedAt
            ))
            .ToListAsync();

        // Search Inquiries
        var inquiries = await _db.RentalInquiries
            .Where(i => i.Name.ToLower().Contains(q) || i.Email.ToLower().Contains(q) || (i.Message != null && i.Message.ToLower().Contains(q)))
            .OrderByDescending(i => i.CreatedAt)
            .Take(10)
            .Select(i => new GlobalSearchResultDto(
                i.Id,
                "Inquiry",
                i.Name,
                i.Email,
                $"Status: {i.Status}",
                i.CreatedAt
            ))
            .ToListAsync();

        // Search Rentals (Tenants)
        var rentals = await _db.RentalRecords
            .Where(r => r.TenantName.ToLower().Contains(q) || r.TenantPhone.ToLower().Contains(q))
            .OrderByDescending(r => r.CreatedAt)
            .Take(10)
            .Select(r => new GlobalSearchResultDto(
                r.Id,
                "Rental",
                r.TenantName,
                $"Tenant for property: {r.PropertyId}", // We'll handle titles in frontend or fetch more if needed
                $"Phone: {r.TenantPhone} | Active: {r.IsActive}",
                r.CreatedAt
            ))
            .ToListAsync();

        return properties.Concat(inquiries).Concat(rentals)
            .OrderByDescending(x => x.CreatedAt)
            .Take(20);
    }
}
