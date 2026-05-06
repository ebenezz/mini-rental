using MiniRent.Backend.Dtos.Inquiry;
using MiniRent.Backend.Dtos.Property;

namespace MiniRent.Backend.Services.Interfaces;

public interface IInquiryService
{
    Task<PagedResult<InquiryDto>> GetAllAsync(InquiryFilterDto filter);
    Task<InquiryDto?> GetByIdAsync(Guid id);
    Task<InquiryDto> CreateAsync(CreateInquiryDto dto, string createdBy);
    Task<InquiryDto> UpdateStatusAsync(Guid id, UpdateInquiryStatusDto dto, string updatedBy);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<InquiryDto>> SearchAsync(string query);
    Task<IEnumerable<InquiryDto>> GetByTenantIdAsync(Guid tenantId);
}


