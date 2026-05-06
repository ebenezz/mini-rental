namespace MiniRent.Backend.Dtos.Dashboard;

public record DashboardDto(
    int TotalProperties,
    int AvailableProperties,
    int RentedProperties,
    int ReservedProperties,
    int MaintenanceProperties,
    int NewInquiriesThisMonth,
    decimal TotalMonthlyRevenue,
    decimal TotalLifetimeRevenue,
    IEnumerable<RecentActivityDto> RecentActivities
);

public record RecentActivityDto(
    string Type, // "rental" | "inquiry" | "property"
    string Description,
    DateTime OccurredAt
);


