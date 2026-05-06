using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniRent.Backend.Dtos.Rental;
using MiniRent.Backend.Services.Interfaces;

namespace MiniRent.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RentalsController : ControllerBase
{
    private readonly IRentalService _rentalService;
    private readonly ILogger<RentalsController> _logger;

    public RentalsController(IRentalService rentalService, ILogger<RentalsController> logger)
    {
        _rentalService = rentalService;
        _logger = logger;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
    private string CurrentUsername => User.FindFirstValue("unique_name") ?? "unknown";

    /// <summary>Get paginated list of rental records with optional filters.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] RentalFilterDto filter)
    {
        // Enforce tenant security: tenants can only see their own rentals
        if (User.IsInRole("Tenant"))
        {
            var tenantId = Guid.Parse(CurrentUserId);
            filter = filter with { TenantId = tenantId };
        }

        var result = await _rentalService.GetAllAsync(filter);
        return Ok(result);
    }

    /// <summary>Get a rental record by ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var rental = await _rentalService.GetByIdAsync(id);
        if (rental is null) return NotFound(new { message = "Rental not found." });

        // Enforce tenant security: tenants can only see their own rentals
        if (User.IsInRole("Tenant"))
        {
            var tenantId = Guid.Parse(CurrentUserId);
            if (rental.TenantId != tenantId)
                return Forbid();
        }

        return Ok(rental);
    }

    /// <summary>Create a new rental for a property.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRentalDto dto)
    {
        try
        {
            var created = await _rentalService.CreateAsync(dto, CurrentUserId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>Update tenant info or notes for a rental.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRentalDto dto)
    {
        try
        {
            var updated = await _rentalService.UpdateAsync(id, dto, CurrentUserId);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>End an active rental and revert property to Available.</summary>
    [HttpPost("{id:guid}/end")]
    public async Task<IActionResult> EndRental(Guid id, [FromBody] EndRentalDto dto)
    {
        try
        {
            var ended = await _rentalService.EndRentalAsync(id, dto, CurrentUserId);
            return Ok(ended);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>Get current tenant's rental history.</summary>
    [HttpGet("my")]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> GetMyRentals()
    {
        var tenantId = Guid.Parse(CurrentUserId);
        var result = await _rentalService.GetByTenantIdAsync(tenantId);
        return Ok(result);
    }

    /// <summary>Create a rental for the current tenant.</summary>
    [HttpPost("rent")]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> Rent([FromBody] TenantRentRequest request)
    {
        try
        {
            var tenantId = Guid.Parse(CurrentUserId);
            var fullName = User.FindFirstValue(ClaimTypes.Name) ?? CurrentUsername;
            
            var dto = new CreateRentalDto(
                request.PropertyId,
                fullName,
                request.Phone,
                tenantId,
                DateTime.UtcNow.Date,
                request.Deposit,
                request.MonthlyRent,
                "Rented via Tenant Portal",
                "Pending"
            );

            var created = await _rentalService.CreateAsync(dto, CurrentUserId);
            return Ok(created);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>Approve a pending rental (Admin/Agent only).</summary>
    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> Approve(Guid id)
    {
        try
        {
            var approved = await _rentalService.ApproveRentalAsync(id, CurrentUserId);
            return Ok(approved);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }
}

public record TenantRentRequest(Guid PropertyId, string Phone, decimal Deposit, decimal MonthlyRent);


