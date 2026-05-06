using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniRent.Backend.Dtos.Search;
using MiniRent.Backend.Services.Interfaces;

namespace MiniRent.Backend.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GlobalSearchResultDto>>> GlobalSearch([FromQuery] string q)
    {
        var results = await _searchService.GlobalSearchAsync(q);
        return Ok(results);
    }
}
