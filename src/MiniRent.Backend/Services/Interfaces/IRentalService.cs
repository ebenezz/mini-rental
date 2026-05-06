using MiniRent.Backend.Dtos.Property;
using MiniRent.Backend.Dtos.Rental;

namespace MiniRent.Backend.Services.Interfaces;

public interface IRentalService
{
    Task<PagedResult<RentalRecordDto>> GetAllAsync(RentalFilterDto filter);
    Task<RentalRecordDto?> GetByIdAsync(Guid id);
    Task<RentalRecordDto> CreateAsync(CreateRentalDto dto, string createdBy);
    Task<RentalRecordDto> UpdateAsync(Guid id, UpdateRentalDto dto, string updatedBy);
    Task<RentalRecordDto> EndRentalAsync(Guid id, EndRentalDto dto, string updatedBy);
    Task<IEnumerable<RentalRecordDto>> GetByTenantIdAsync(Guid tenantId);
    Task<RentalRecordDto> ApproveRentalAsync(Guid id, string updatedBy);
}


