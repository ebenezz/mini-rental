using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniRent.Backend.Dtos.Inquiry;
using MiniRent.Backend.Services.Interfaces;

namespace MiniRent.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InquiriesController : ControllerBase
{
    private readonly IInquiryService _inquiryService;
    private readonly ILogger<InquiriesController> _logger;

    public InquiriesController(IInquiryService inquiryService, ILogger<InquiriesController> logger)
    {
        _inquiryService = inquiryService;
        _logger = logger;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
    private string CurrentUsername => User.FindFirstValue("unique_name") ?? "unknown";

    /// <summary>Get paginated list of inquiries with optional filters.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] InquiryFilterDto filter)
    {
        // Enforce tenant security: tenants can only see their own inquiries
        if (User.IsInRole("Tenant"))
        {
            var tenantId = Guid.Parse(CurrentUserId);
            filter = filter with { TenantId = tenantId };
        }

        var result = await _inquiryService.GetAllAsync(filter);
        return Ok(result);
    }

    /// <summary>Get an inquiry by ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var inquiry = await _inquiryService.GetByIdAsync(id);
        if (inquiry is null) return NotFound(new { message = "Inquiry not found." });

        // Enforce tenant security
        if (User.IsInRole("Tenant"))
        {
            var tenantId = Guid.Parse(CurrentUserId);
            if (inquiry.TenantId != tenantId)
                return Forbid();
        }

        return Ok(inquiry);
    }

    /// <summary>Create a new inquiry.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInquiryDto dto)
    {
        try
        {
            var created = await _inquiryService.CreateAsync(dto, CurrentUserId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>Update the status of an inquiry.</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateInquiryStatusDto dto)
    {
        try
        {
            var updated = await _inquiryService.UpdateStatusAsync(id, dto, CurrentUserId);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    /// <summary>Hard-delete an inquiry.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _inquiryService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>Search inquiries by name or email.</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest(new { message = "Search query cannot be empty." });

        var results = await _inquiryService.SearchAsync(q);
        return Ok(results);
    }

    /// <summary>Get current tenant's inquiries.</summary>
    [HttpGet("my")]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> GetMyInquiries()
    {
        var tenantId = Guid.Parse(CurrentUserId);
        var result = await _inquiryService.GetByTenantIdAsync(tenantId);
        return Ok(result);
    }
}


