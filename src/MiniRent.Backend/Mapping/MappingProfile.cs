using AutoMapper;
using MiniRent.Backend.Dtos.Auth;
using MiniRent.Backend.Dtos.Dashboard;
using MiniRent.Backend.Dtos.Inquiry;
using MiniRent.Backend.Dtos.Property;
using MiniRent.Backend.Dtos.Rental;
using MiniRent.Backend.Models;

namespace MiniRent.Backend.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User
        CreateMap<User, UserProfileDto>()
            .ConstructUsing(u => new UserProfileDto(u.Id, u.Username, u.FullName, u.Role.ToString(), u.CreatedAt, u.Email, u.Phone));

        // Property
        CreateMap<Property, PropertyDto>()
            .ConstructUsing(p => new PropertyDto(
                p.Id, p.Title, p.Address, p.AreaSqm, p.Bedrooms, p.Floor,
                p.MonthlyRent, p.Status.ToString(), p.Description, p.ImageUrl,
                p.CreatedAt, p.CreatedBy, p.UpdatedAt, p.UpdatedBy,
                p.Feedbacks.Any() ? p.Feedbacks.Average(f => (double)f.Rating) : 0));

        CreateMap<Property, PropertyListDto>()
            .ConstructUsing(p => new PropertyListDto(
                p.Id, p.Title, p.Address, p.Bedrooms, p.MonthlyRent, p.Status.ToString(), p.ImageUrl,
                p.Feedbacks.Any() ? p.Feedbacks.Average(f => (double)f.Rating) : 0));

        // RentalRecord
        CreateMap<RentalRecord, RentalRecordDto>()
            .ConstructUsing(r => new RentalRecordDto(
                r.Id, r.PropertyId,
                r.Property != null ? r.Property.Title : string.Empty,
                r.Property != null ? r.Property.Address : string.Empty,
                r.TenantName, r.TenantPhone, r.TenantId, r.StartDate, r.EndDate,
                r.Deposit, r.MonthlyRent, r.Notes, r.Status.ToString(), r.IsActive, r.TotalPaid, r.CreatedAt));

        // RentalInquiry
        CreateMap<RentalInquiry, InquiryDto>()
            .ConstructUsing(i => new InquiryDto(
                i.Id, i.PropertyId, i.TenantId,
                i.Property != null ? i.Property.Title : null,
                i.Name, i.Phone, i.Email, i.Message, i.Response,
                i.Status.ToString(), i.CreatedAt));

        // Notification
        CreateMap<Notification, MiniRent.Backend.Dtos.Notification.NotificationDto>()
            .ConstructUsing(n => new MiniRent.Backend.Dtos.Notification.NotificationDto(
                n.Id, n.Title, n.Message, n.Type.ToString(), n.IsRead, n.RelatedEntityId, n.RelatedEntityType, n.CreatedAt));

        // Dto -> Entity Maps
        CreateMap<CreatePropertyDto, Property>();
        CreateMap<UpdatePropertyDto, Property>();
        CreateMap<CreateRentalDto, RentalRecord>();
        CreateMap<UpdateRentalDto, RentalRecord>();
        CreateMap<CreateInquiryDto, RentalInquiry>();
    }
}


