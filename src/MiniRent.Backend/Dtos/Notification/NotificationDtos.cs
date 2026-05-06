using MiniRent.Backend.Models;

namespace MiniRent.Backend.Dtos.Notification;

public record NotificationDto(
    Guid Id,
    string Title,
    string Message,
    string Type,
    bool IsRead,
    string? RelatedEntityId,
    string? RelatedEntityType,
    DateTime CreatedAt
);

public record CreateNotificationDto(
    Guid UserId,
    string Title,
    string Message,
    NotificationType Type,
    string? RelatedEntityId = null,
    string? RelatedEntityType = null
);
