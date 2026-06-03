using Intelli_Code.Models;
using Intelli_Code.Services;
using Microsoft.AspNetCore.Mvc;

namespace Intelli_Code.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentController : ControllerBase
{
    private readonly DocumentService _documentService;

    public DocumentController(DocumentService documentService)
    {
        _documentService = documentService;
    }

    /// <summary>Upload a document — it will be chunked and embedded automatically.</summary>
    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromBody] UploadDocumentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DocumentName) || string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest(new { message = "DocumentName and Content are required." });
        }

        try
        {
            var chunksCreated = await _documentService.UploadDocumentAsync(request);
            return Ok(new { chunksCreated });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new
            {
                message = "Upload failed due to an upstream AI service issue.",
                detail = ex.Message
            });
        }
    }
}
