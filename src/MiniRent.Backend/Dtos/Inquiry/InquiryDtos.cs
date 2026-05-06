using System.ComponentModel.DataAnnotations;

namespace MiniRent.Backend.Dtos.Inquiry;

public record InquiryDto(
    Guid Id,
    Guid? PropertyId,
    Guid? TenantId,
    string? PropertyTitle,
    string Name,
    string Phone,
    string Email,
    string Message,
    string? Response,
    string Status,
    DateTime CreatedAt
);

public record CreateInquiryDto(
    Guid? PropertyId,
    [Required, StringLength(100)] string Name,
    [Required, Phone, StringLength(20)] string Phone,
    [Required, EmailAddress, StringLength(100)] string Email,
    [Required, StringLength(1000)] string Message
);

public record UpdateInquiryStatusDto(
    [Required] string Status, // "Contacted" | "Rejected" | "Converted"
    [StringLength(2000)] string? Response = null
);

public record InquiryFilterDto(
    string? Status,
    Guid? PropertyId,
    Guid? TenantId,
    DateTime? FromDate,
    DateTime? ToDate,
    int Page = 1,
    int PageSize = 10
);


