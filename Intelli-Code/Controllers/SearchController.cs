using Intelli_Code.Models;
using Intelli_Code.Services;
using Microsoft.AspNetCore.Mvc;

namespace Intelli_Code.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly SearchService _searchService;

    public SearchController(SearchService searchService)
    {
        _searchService = searchService;
    }

    /// <summary>Semantic search — returns the most relevant document chunks for a query.</summary>
    [HttpPost]
    public async Task<ActionResult<List<SearchResult>>> Search([FromBody] SearchRequest request)
    {
        var results = await _searchService.SearchAsync(request.Query, request.TopK);
        return Ok(results);
    }
}
