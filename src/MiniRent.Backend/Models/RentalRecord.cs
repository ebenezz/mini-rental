using MiniRent.Backend.Enums;

namespace MiniRent.Backend.Models;

public class RentalRecord : BaseEntity
{
    public Guid PropertyId { get; set; }
    public Guid? TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string TenantPhone { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Deposit { get; set; }
    public decimal MonthlyRent { get; set; }
    public string? Notes { get; set; }
    public RentalStatus Status { get; set; } = RentalStatus.Active;
    public bool IsActive => Status == RentalStatus.Active;

    // Computed
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public decimal? TotalPaid { get; set; }

    // Navigation
    public Property Property { get; set; } = null!;
}


