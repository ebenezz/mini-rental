using MiniRent.Backend.Dtos.Feedback;

namespace MiniRent.Backend.Services.Interfaces;

public interface IFeedbackService
{
    Task<FeedbackDto> AddFeedbackAsync(Guid tenantId, CreateFeedbackDto dto);
    Task<IEnumerable<FeedbackDto>> GetPropertyFeedbacksAsync(Guid propertyId);
    Task<IEnumerable<FeedbackDto>> GetMyFeedbacksAsync(Guid tenantId);
}
