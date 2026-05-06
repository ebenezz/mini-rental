using MiniRent.Backend.Dtos.Property;
using MiniRent.Backend.Enums;

namespace MiniRent.Backend.Services.Interfaces;

public interface IPropertyService
{
    Task<PagedResult<PropertyListDto>> GetAllAsync(PropertyFilterDto filter);
    Task<PropertyDto?> GetByIdAsync(Guid id);
    Task<PropertyDto> CreateAsync(CreatePropertyDto dto, string createdBy);
    Task<PropertyDto> UpdateAsync(Guid id, UpdatePropertyDto dto, string updatedBy);
    Task DeleteAsync(Guid id);
    Task<PropertyDto> ChangeStatusAsync(Guid id, PropertyStatus status, string updatedBy);
    Task<IEnumerable<PropertyListDto>> SearchAsync(string query);
}


