using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MiniRent.Backend.Dtos.Property;
using MiniRent.Backend.Dtos.Rental;
using MiniRent.Backend.Services.Interfaces;
using MiniRent.Backend.Enums;
using MiniRent.Backend.Data;
using MiniRent.Backend.Dtos.Notification;
using MiniRent.Backend.Models;

namespace MiniRent.Backend.Services;

public class RentalService : IRentalService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public RentalService(AppDbContext db, IMapper mapper, INotificationService notificationService)
    {
        _db = db;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    public async Task<PagedResult<RentalRecordDto>> GetAllAsync(RentalFilterDto filter)
    {
        var query = _db.RentalRecords
            .Include(r => r.Property)
            .AsQueryable();

        if (filter.PropertyId.HasValue)
            query = query.Where(r => r.PropertyId == filter.PropertyId.Value);

        if (filter.TenantId.HasValue)
            query = query.Where(r => r.TenantId == filter.TenantId.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(r => r.StartDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(r => r.StartDate <= filter.ToDate.Value);

        if (!string.IsNullOrEmpty(filter.Status))
        {
            if (Enum.TryParse<RentalStatus>(filter.Status, true, out var status))
                query = query.Where(r => r.Status == status);
        }

        query = query.OrderByDescending(r => r.StartDate);

        var total = await query.CountAsync();
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<RentalRecordDto>(
            _mapper.Map<IEnumerable<RentalRecordDto>>(items),
            total, filter.Page, filter.PageSize,
            (int)Math.Ceiling((double)total / filter.PageSize));
    }

    public async Task<RentalRecordDto?> GetByIdAsync(Guid id)
    {
        var rental = await _db.RentalRecords
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == id);

        return rental is null ? null : _mapper.Map<RentalRecordDto>(rental);
    }

    public async Task<RentalRecordDto> CreateAsync(CreateRentalDto dto, string createdBy)
    {
        var property = await _db.Properties.FindAsync(dto.PropertyId)
            ?? throw new KeyNotFoundException("Property not found.");

        if (property.Status == PropertyStatus.Rented)
            throw new InvalidOperationException("Property is already rented.");

        if (!Enum.TryParse<RentalStatus>(dto.Status, true, out var status))
        {
            status = RentalStatus.Active;
        }

        var rental = new Models.RentalRecord
        {
            PropertyId = dto.PropertyId,
            TenantName = dto.TenantName,
            TenantPhone = dto.TenantPhone,
            StartDate = dto.StartDate,
            Deposit = dto.Deposit,
            MonthlyRent = dto.MonthlyRent,
            Notes = dto.Notes,
            Status = status,
            CreatedBy = createdBy,
            TenantId = dto.TenantId
        };

        // Only mark property as Rented if it's Active immediately
        if (rental.Status == RentalStatus.Active)
        {
            property.Status = PropertyStatus.Rented;
            property.UpdatedAt = DateTime.UtcNow;
            property.UpdatedBy = createdBy;
        }

        _db.RentalRecords.Add(rental);
        await _db.SaveChangesAsync();

        // Reload with property
        await _db.Entry(rental).Reference(r => r.Property).LoadAsync();

        // Notify Tenant if they are a registered user
        if (rental.TenantId.HasValue)
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto(
                rental.TenantId.Value,
                "New Rental Record Created",
                $"A rental record for '{property.Title}' has been created for you.",
                NotificationType.RentalUpdate,
                rental.Id.ToString(),
                "Rental"
            ));
        }

        return _mapper.Map<RentalRecordDto>(rental);
    }

    public async Task<RentalRecordDto> UpdateAsync(Guid id, UpdateRentalDto dto, string updatedBy)
    {
        var rental = await _db.RentalRecords
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new KeyNotFoundException("Rental record not found.");

        rental.TenantName = dto.TenantName;
        rental.TenantPhone = dto.TenantPhone;
        rental.Notes = dto.Notes;
        rental.UpdatedAt = DateTime.UtcNow;
        rental.UpdatedBy = updatedBy;

        await _db.SaveChangesAsync();
        return _mapper.Map<RentalRecordDto>(rental);
    }

    public async Task<RentalRecordDto> EndRentalAsync(Guid id, EndRentalDto dto, string updatedBy)
    {
        var rental = await _db.RentalRecords
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new KeyNotFoundException("Rental record not found.");

        if (rental.Status != RentalStatus.Active)
            throw new InvalidOperationException("Only active rentals can be ended.");

        rental.EndDate = dto.EndDate;
        rental.Status = RentalStatus.Ended;
        rental.UpdatedAt = DateTime.UtcNow;
        rental.UpdatedBy = updatedBy;

        // Calculate total paid: (Months between start and end) * monthly rent
        var months = ((rental.EndDate.Value.Year - rental.StartDate.Year) * 12) + rental.EndDate.Value.Month - rental.StartDate.Month;
        if (rental.EndDate.Value.Day >= rental.StartDate.Day) months++; // Count partial month if end day >= start day
        if (months < 1) months = 1; // Minimum 1 month charge
        
        rental.TotalPaid = (decimal)months * rental.MonthlyRent;

        if (rental.Property != null)
        {
            rental.Property.Status = PropertyStatus.Available;
            rental.Property.UpdatedAt = DateTime.UtcNow;
            rental.Property.UpdatedBy = updatedBy;
        }

        await _db.SaveChangesAsync();
        return _mapper.Map<RentalRecordDto>(rental);
    }

    public async Task<IEnumerable<RentalRecordDto>> GetByTenantIdAsync(Guid tenantId)
    {
        var results = await _db.RentalRecords
            .Include(r => r.Property)
            .Where(r => r.TenantId == tenantId)
            .OrderByDescending(r => r.StartDate)
            .ToListAsync();

        return _mapper.Map<IEnumerable<RentalRecordDto>>(results);
    }

    public async Task<RentalRecordDto> ApproveRentalAsync(Guid id, string updatedBy)
    {
        var rental = await _db.RentalRecords
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new KeyNotFoundException("Rental record not found.");

        if (rental.Status != RentalStatus.Pending)
            throw new InvalidOperationException("Only pending rentals can be approved.");

        var hasActiveRental = await _db.RentalRecords
            .AnyAsync(r => r.PropertyId == rental.PropertyId && r.Status == RentalStatus.Active && r.Id != id);
            
        if (hasActiveRental)
            throw new InvalidOperationException("Property is already rented to someone else.");

        rental.Status = RentalStatus.Active;
        rental.UpdatedAt = DateTime.UtcNow;
        rental.UpdatedBy = updatedBy;

        if (rental.Property.Status != PropertyStatus.Rented)
        {
            rental.Property.Status = PropertyStatus.Rented;
            rental.Property.UpdatedAt = DateTime.UtcNow;
            rental.Property.UpdatedBy = updatedBy;
        }

        await _db.SaveChangesAsync();

        // Notify Tenant
        if (rental.TenantId.HasValue)
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto(
                rental.TenantId.Value,
                "Rental Approved!",
                $"Your rental application for '{rental.Property.Title}' has been approved.",
                NotificationType.Success,
                rental.Id.ToString(),
                "Rental"
            ));
        }

        return _mapper.Map<RentalRecordDto>(rental);
    }
}


