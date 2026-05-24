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
        var chunksCreated = await _documentService.UploadDocumentAsync(request);
        return Ok(new { chunksCreated });
    }
}
