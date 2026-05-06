using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MiniRent.Backend.Dtos.Inquiry;
using MiniRent.Backend.Dtos.Property;
using MiniRent.Backend.Services.Interfaces;
using MiniRent.Backend.Enums;
using MiniRent.Backend.Data;
using MiniRent.Backend.Dtos.Notification;
using MiniRent.Backend.Models;

namespace MiniRent.Backend.Services;

public class InquiryService : IInquiryService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public InquiryService(AppDbContext db, IMapper mapper, INotificationService notificationService)
    {
        _db = db;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    public async Task<PagedResult<InquiryDto>> GetAllAsync(InquiryFilterDto filter)
    {
        var query = _db.RentalInquiries
            .Include(i => i.Property)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Status) &&
            Enum.TryParse<InquiryStatus>(filter.Status, true, out var status))
            query = query.Where(i => i.Status == status);

        if (filter.PropertyId.HasValue)
            query = query.Where(i => i.PropertyId == filter.PropertyId.Value);

        if (filter.TenantId.HasValue)
            query = query.Where(i => i.TenantId == filter.TenantId.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(i => i.CreatedAt >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(i => i.CreatedAt <= filter.ToDate.Value);

        query = query.OrderByDescending(i => i.CreatedAt);

        var total = await query.CountAsync();
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<InquiryDto>(
            _mapper.Map<IEnumerable<InquiryDto>>(items),
            total, filter.Page, filter.PageSize,
            (int)Math.Ceiling((double)total / filter.PageSize));
    }

    public async Task<InquiryDto?> GetByIdAsync(Guid id)
    {
        var inquiry = await _db.RentalInquiries
            .Include(i => i.Property)
            .FirstOrDefaultAsync(i => i.Id == id);

        return inquiry is null ? null : _mapper.Map<InquiryDto>(inquiry);
    }

    public async Task<InquiryDto> CreateAsync(CreateInquiryDto dto, string createdBy)
    {
        if (dto.PropertyId.HasValue)
        {
            var exists = await _db.Properties.AnyAsync(p => p.Id == dto.PropertyId.Value);
            if (!exists) throw new KeyNotFoundException("Property not found.");
        }

        var inquiry = new Models.RentalInquiry
        {
            PropertyId = dto.PropertyId,
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            Message = dto.Message,
            Status = InquiryStatus.New,
            CreatedBy = createdBy,
            TenantId = Guid.TryParse(createdBy, out var tid) ? tid : null
        };

        _db.RentalInquiries.Add(inquiry);
        await _db.SaveChangesAsync();

        if (inquiry.PropertyId.HasValue)
            await _db.Entry(inquiry).Reference(i => i.Property).LoadAsync();

        // Notify Property Owner (Agent or Admin who created it)
        if (inquiry.Property != null)
        {
            var adminId = Guid.Parse("00000000-0000-0000-0000-000000000001"); // Default to system admin if unknown
            // In a real app, you'd find the Agent's ID here. For now, notify Admin.
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto(
                adminId,
                "New Inquiry Received",
                $"You have a new inquiry for '{inquiry.Property.Title}' from {inquiry.Name}.",
                NotificationType.InquiryUpdate,
                inquiry.Id.ToString(),
                "Inquiry"
            ));
        }

        return _mapper.Map<InquiryDto>(inquiry);
    }

    public async Task<InquiryDto> UpdateStatusAsync(Guid id, UpdateInquiryStatusDto dto, string updatedBy)
    {
        var inquiry = await _db.RentalInquiries
            .Include(i => i.Property)
            .FirstOrDefaultAsync(i => i.Id == id)
            ?? throw new KeyNotFoundException("Inquiry not found.");

        if (!Enum.TryParse<InquiryStatus>(dto.Status, true, out var status))
            throw new ArgumentException("Invalid status. Use 'Contacted', 'Rejected', or 'Converted'.");

        inquiry.Status = status;
        if (dto.Response != null)
        {
            inquiry.Response = dto.Response;
        }
        inquiry.UpdatedAt = DateTime.UtcNow;
        inquiry.UpdatedBy = updatedBy;

        await _db.SaveChangesAsync();

        // Notify Tenant if they are a registered user
        if (inquiry.TenantId.HasValue)
        {
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto(
                inquiry.TenantId.Value,
                "Inquiry Updated",
                $"Your inquiry for '{inquiry.Property?.Title ?? "Property"}' has been updated to {status}.",
                NotificationType.Info,
                inquiry.Id.ToString(),
                "Inquiry"
            ));
        }

        return _mapper.Map<InquiryDto>(inquiry);
    }

    public async Task DeleteAsync(Guid id)
    {
        var inquiry = await _db.RentalInquiries.FindAsync(id)
            ?? throw new KeyNotFoundException("Inquiry not found.");

        // Hard delete for inquiries
        _db.RentalInquiries.Remove(inquiry);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<InquiryDto>> SearchAsync(string query)
    {
        var results = await _db.RentalInquiries
            .Include(i => i.Property)
            .Where(i => i.Name.Contains(query) || i.Email.Contains(query) ||
                        (i.Property != null && i.Property.Address.Contains(query)))
            .Take(20)
            .ToListAsync();

        return _mapper.Map<IEnumerable<InquiryDto>>(results);
    }

    public async Task<IEnumerable<InquiryDto>> GetByTenantIdAsync(Guid tenantId)
    {
        var results = await _db.RentalInquiries
            .Include(i => i.Property)
            .Where(i => i.TenantId == tenantId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        return _mapper.Map<IEnumerable<InquiryDto>>(results);
    }
}


