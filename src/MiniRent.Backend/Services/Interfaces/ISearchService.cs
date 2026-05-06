using MiniRent.Backend.Dtos.Search;

namespace MiniRent.Backend.Services.Interfaces;

public interface ISearchService
{
    Task<IEnumerable<GlobalSearchResultDto>> GlobalSearchAsync(string query);
}
