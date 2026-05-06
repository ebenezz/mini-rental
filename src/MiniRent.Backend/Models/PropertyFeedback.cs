using System.ComponentModel.DataAnnotations;

namespace MiniRent.Backend.Models;

public class PropertyFeedback : BaseEntity
{
    public Guid TenantId { get; set; }
    public Guid PropertyId { get; set; }
    
    [Range(1, 5)]
    public int Rating { get; set; }
    
    [MaxLength(1000)]
    public string Comment { get; set; } = string.Empty;

    // Navigation
    public User Tenant { get; set; } = null!;
    public Property Property { get; set; } = null!;
}
