using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MiniRent.Backend.Data;
using MiniRent.Backend.Dtos.Property;
using MiniRent.Backend.Enums;
using MiniRent.Backend.Models;
using MiniRent.Backend.Services.Interfaces;

namespace MiniRent.Backend.Services;

public class PropertyService : IPropertyService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public PropertyService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<PropertyListDto>> GetAllAsync(PropertyFilterDto filter)
    {
        var query = _db.Properties.AsQueryable();

        if (!string.IsNullOrEmpty(filter.Status))
        {
            if (Enum.TryParse<PropertyStatus>(filter.Status, true, out var status))
                query = query.Where(p => p.Status == status);
        }

        if (filter.Bedrooms.HasValue)
            query = query.Where(p => p.Bedrooms == filter.Bedrooms.Value);

        if (filter.MinRent.HasValue)
            query = query.Where(p => p.MonthlyRent >= filter.MinRent.Value);

        if (filter.MaxRent.HasValue)
            query = query.Where(p => p.MonthlyRent <= filter.MaxRent.Value);

        if (!string.IsNullOrEmpty(filter.AddressSearch))
            query = query.Where(p => EF.Functions.Like(p.Address, $"%{filter.AddressSearch}%"));

        query = filter.SortBy switch
        {
            "rent_asc" => query.OrderBy(p => p.MonthlyRent),
            "rent_desc" => query.OrderByDescending(p => p.MonthlyRent),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(p => new PropertyListDto(
                p.Id, p.Title, p.Address, p.Bedrooms, p.MonthlyRent, 
                p.Status.ToString(), p.ImageUrl, 0 // Add AverageRating logic if needed later
            ))
            .ToListAsync();

        return new PagedResult<PropertyListDto>(
            items, total, filter.Page, filter.PageSize,
            (int)Math.Ceiling((double)total / filter.PageSize));
    }

    public async Task<PropertyDto?> GetByIdAsync(Guid id)
    {
        var property = await _db.Properties.FindAsync(id);
        return property is null ? null : _mapper.Map<PropertyDto>(property);
    }

    public async Task<PropertyDto> CreateAsync(CreatePropertyDto dto, string createdBy)
    {
        var property = _mapper.Map<Property>(dto);
        property.Status = PropertyStatus.Available;
        property.CreatedAt = DateTime.UtcNow;
        property.CreatedBy = createdBy;

        _db.Properties.Add(property);
        await _db.SaveChangesAsync();

        return _mapper.Map<PropertyDto>(property);
    }

    public async Task<PropertyDto> UpdateAsync(Guid id, UpdatePropertyDto dto, string updatedBy)
    {
        var property = await _db.Properties.FindAsync(id)
            ?? throw new KeyNotFoundException("Property not found.");

        _mapper.Map(dto, property);
        property.UpdatedAt = DateTime.UtcNow;
        property.UpdatedBy = updatedBy;

        await _db.SaveChangesAsync();
        return _mapper.Map<PropertyDto>(property);
    }

    public async Task DeleteAsync(Guid id)
    {
        var property = await _db.Properties.FindAsync(id)
            ?? throw new KeyNotFoundException("Property not found.");

        if (await _db.RentalRecords.AnyAsync(r => r.PropertyId == id && r.Status == RentalStatus.Active))
            throw new InvalidOperationException("Cannot delete property with active rentals.");

        property.IsDeleted = true;
        property.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task<PropertyDto> ChangeStatusAsync(Guid id, PropertyStatus status, string updatedBy)
    {
        var property = await _db.Properties.FindAsync(id)
            ?? throw new KeyNotFoundException("Property not found.");

        property.Status = status;
        property.UpdatedAt = DateTime.UtcNow;
        property.UpdatedBy = updatedBy;

        await _db.SaveChangesAsync();
        return _mapper.Map<PropertyDto>(property);
    }

    public async Task<IEnumerable<PropertyListDto>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Array.Empty<PropertyListDto>();

        return await _db.Properties
            .Where(p => EF.Functions.Like(p.Title, $"%{query}%") || EF.Functions.Like(p.Address, $"%{query}%"))
            .Take(10)
            .Select(p => new PropertyListDto(
                p.Id, p.Title, p.Address, p.Bedrooms, p.MonthlyRent,
                p.Status.ToString(), p.ImageUrl, 0))
            .ToListAsync();
    }
}
