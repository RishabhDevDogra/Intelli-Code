using Intelli_Code.Models;
using Intelli_Code.Services;
using Microsoft.AspNetCore.Mvc;

namespace Intelli_Code.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RagController : ControllerBase
{
    private readonly RagService _ragService;

    public RagController(RagService ragService)
    {
        _ragService = ragService;
    }

    /// <summary>Ask a question — retrieves relevant chunks and generates an AI answer.</summary>
    [HttpPost("ask")]
    public async Task<ActionResult<AskResponse>> Ask([FromBody] AskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest(new { message = "Question is required." });
        }

        try
        {
            var response = await _ragService.AskAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(503, new
            {
                message = "RAG answer generation failed due to an upstream AI service issue.",
                detail = ex.Message
            });
        }
    }
}
