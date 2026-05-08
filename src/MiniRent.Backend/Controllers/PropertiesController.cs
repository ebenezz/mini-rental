using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniRent.Backend.Dtos.Property;
using MiniRent.Backend.Enums;
using MiniRent.Backend.Services.Interfaces;

namespace MiniRent.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly IFileService _fileService;

    public PropertiesController(IPropertyService propertyService, IFileService fileService)
    {
        _propertyService = propertyService;
        _fileService = fileService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<PropertyListDto>>> GetAll([FromQuery] PropertyFilterDto filter)
    {
        var result = await _propertyService.GetAllAsync(filter);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<PropertyDto>> GetById(Guid id)
    {
        var property = await _propertyService.GetByIdAsync(id);
        if (property == null) return NotFound();
        return Ok(property);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PropertyDto>> Create([FromForm] CreatePropertyDto dto)
    {
        if (dto.Image != null)
        {
            dto.ImageUrl = await _fileService.SaveFileAsync(dto.Image, "properties");
        }

        var createdBy = User.FindFirstValue(ClaimTypes.Name) ?? "system";
        var property = await _propertyService.CreateAsync(dto, createdBy);
        return CreatedAtAction(nameof(GetById), new { id = property.Id }, property);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PropertyDto>> Update(Guid id, [FromForm] UpdatePropertyDto dto)
    {
        if (dto.Image != null)
        {
            dto.ImageUrl = await _fileService.SaveFileAsync(dto.Image, "properties");
        }

        var updatedBy = User.FindFirstValue(ClaimTypes.Name) ?? "system";
        var property = await _propertyService.UpdateAsync(id, dto, updatedBy);
        return Ok(property);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            await _propertyService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PropertyDto>> ChangeStatus(Guid id, [FromBody] PropertyStatusUpdateDto dto)
    {
        if (!Enum.TryParse<PropertyStatus>(dto.Status, true, out var status))
            return BadRequest("Invalid status.");

        var updatedBy = User.FindFirstValue(ClaimTypes.Name) ?? "system";
        var property = await _propertyService.ChangeStatusAsync(id, status, updatedBy);
        return Ok(property);
    }

    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<PropertyListDto>>> Search([FromQuery] string query)
    {
        var results = await _propertyService.SearchAsync(query);
        return Ok(results);
    }
}
