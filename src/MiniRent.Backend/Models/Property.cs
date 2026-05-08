using MiniRent.Backend.Enums;

namespace MiniRent.Backend.Models;

public class Property : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double AreaSqm { get; set; }
    public int Bedrooms { get; set; }
    public int Floor { get; set; }
    public decimal MonthlyRent { get; set; }
    public PropertyStatus Status { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public Guid? UserId { get; set; }

    // Navigation
    public virtual ICollection<RentalRecord> RentalRecords { get; set; } = new List<RentalRecord>();
    public virtual ICollection<RentalInquiry> Inquiries { get; set; } = new List<RentalInquiry>();
    public virtual ICollection<PropertyFeedback> Feedbacks { get; set; } = new List<PropertyFeedback>();
}
