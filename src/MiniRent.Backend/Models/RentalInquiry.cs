using MiniRent.Backend.Enums;

namespace MiniRent.Backend.Models;

public class RentalInquiry : BaseEntity
{
    public Guid? PropertyId { get; set; }
    public Guid? TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Response { get; set; }
    public InquiryStatus Status { get; set; } = InquiryStatus.New;

    // Navigation
    public Property? Property { get; set; }
}


