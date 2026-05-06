using MiniRent.Backend.Enums;

namespace MiniRent.Backend.Models;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; } = NotificationType.Info;
    public bool IsRead { get; set; } = false;
    public string? RelatedEntityId { get; set; }
    public string? RelatedEntityType { get; set; } // e.g., "Rental", "Inquiry"

    // Navigation
    public User User { get; set; } = null!;
}

public enum NotificationType
{
    Info,
    Success,
    Warning,
    Error,
    RentalUpdate,
    InquiryUpdate
}
