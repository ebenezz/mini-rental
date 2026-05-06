using System.ComponentModel.DataAnnotations;

namespace MiniRent.Backend.Dtos.Rental;

public record RentalRecordDto(
    Guid Id,
    Guid PropertyId,
    string PropertyTitle,
    string PropertyAddress,
    string TenantName,
    string TenantPhone,
    Guid? TenantId,
    DateTime StartDate,
    DateTime? EndDate,
    decimal Deposit,
    decimal MonthlyRent,
    string? Notes,
    string Status,
    bool IsActive,
    decimal? TotalPaid,
    DateTime CreatedAt
);

public record CreateRentalDto(
    [Required] Guid PropertyId,
    [Required, StringLength(100)] string TenantName,
    [Required, Phone, StringLength(20)] string TenantPhone,
    Guid? TenantId,
    [Required] DateTime StartDate,
    [Range(0, 1000000)] decimal Deposit,
    [Range(1, 1000000)] decimal MonthlyRent,
    [StringLength(1000)] string? Notes,
    string? Status = "Active"
);

public record UpdateRentalDto(
    [Required, StringLength(100)] string TenantName,
    [Required, Phone, StringLength(20)] string TenantPhone,
    [StringLength(1000)] string? Notes
);

public record EndRentalDto(
    [Required] DateTime EndDate
);

public record RentalFilterDto(
    Guid? PropertyId,
    Guid? TenantId,
    DateTime? FromDate,
    DateTime? ToDate,
    string? Status,
    int Page = 1,
    int PageSize = 10
);


