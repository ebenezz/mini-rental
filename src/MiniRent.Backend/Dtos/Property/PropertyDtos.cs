using System.ComponentModel.DataAnnotations;
using MiniRent.Backend.Enums;

namespace MiniRent.Backend.Dtos.Property;

public record PropertyDto(
    Guid Id,
    string Title,
    string Address,
    double AreaSqm,
    int Bedrooms,
    int Floor,
    decimal MonthlyRent,
    string Status,
    string? Description,
    string? ImageUrl,
    DateTime CreatedAt,
    string? CreatedBy,
    DateTime? UpdatedAt,
    string? UpdatedBy,
    double AverageRating = 0
);

public record PropertyListDto(
    Guid Id,
    string Title,
    string Address,
    int Bedrooms,
    decimal MonthlyRent,
    string Status,
    string? ImageUrl,
    double AverageRating = 0
);

public class CreatePropertyDto
{
    [Required, StringLength(100)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(200)] public string Address { get; set; } = string.Empty;
    [Range(1, 10000)] public double AreaSqm { get; set; }
    [Range(1, 20)] public int Bedrooms { get; set; }
    [Range(0, 100)] public int Floor { get; set; }
    [Range(1, 1000000)] public decimal MonthlyRent { get; set; }
    [StringLength(1000)] public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public Microsoft.AspNetCore.Http.IFormFile? Image { get; set; }
}

public class UpdatePropertyDto
{
    [Required, StringLength(100)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(200)] public string Address { get; set; } = string.Empty;
    [Range(1, 10000)] public double AreaSqm { get; set; }
    [Range(1, 20)] public int Bedrooms { get; set; }
    [Range(0, 100)] public int Floor { get; set; }
    [Range(1, 1000000)] public decimal MonthlyRent { get; set; }
    [StringLength(1000)] public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public Microsoft.AspNetCore.Http.IFormFile? Image { get; set; }
}

public record PropertyFilterDto(
    string? Status,
    int? Bedrooms,
    decimal? MinRent,
    decimal? MaxRent,
    string? AddressSearch,
    string? SortBy, // "rent_asc" | "rent_desc"
    int Page = 1,
    int PageSize = 10
);

public record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);

public record PropertyStatusUpdateDto(string Status);
