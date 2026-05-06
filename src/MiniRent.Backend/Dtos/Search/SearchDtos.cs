namespace MiniRent.Backend.Dtos.Search;

public record GlobalSearchResultDto(
    Guid Id,
    string Type, // "Property", "Inquiry", "Rental"
    string Title,
    string Description,
    string? AdditionalInfo,
    DateTime CreatedAt
);
