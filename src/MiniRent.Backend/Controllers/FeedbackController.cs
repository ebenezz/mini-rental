using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniRent.Backend.Dtos.Feedback;
using MiniRent.Backend.Services.Interfaces;
using System.Security.Claims;

namespace MiniRent.Backend.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FeedbackController : ControllerBase
{
    private readonly IFeedbackService _feedbackService;

    public FeedbackController(IFeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }

    [HttpPost]
    [Authorize(Roles = "Tenant")]
    public async Task<ActionResult<FeedbackDto>> Create(CreateFeedbackDto dto)
    {
        var tenantId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _feedbackService.AddFeedbackAsync(tenantId, dto);
        return Ok(result);
    }

    [HttpGet("property/{propertyId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<FeedbackDto>>> GetByProperty(Guid propertyId)
    {
        var result = await _feedbackService.GetPropertyFeedbacksAsync(propertyId);
        return Ok(result);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Tenant")]
    public async Task<ActionResult<IEnumerable<FeedbackDto>>> GetMyFeedbacks()
    {
        var tenantId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _feedbackService.GetMyFeedbacksAsync(tenantId);
        return Ok(result);
    }
}
