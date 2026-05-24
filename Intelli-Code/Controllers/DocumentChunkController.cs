using Intelli_Code.Models;
using Intelli_Code.Services;
using Microsoft.AspNetCore.Mvc;

namespace Intelli_Code.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentChunkController : ControllerBase
{
    private readonly DocumentChunkService _service;

    public DocumentChunkController(DocumentChunkService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<DocumentChunkModel>>> GetAll()
    {
        var chunks = await _service.GetAllAsync();
        return Ok(chunks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DocumentChunkModel>> GetById(Guid id)
    {
        var chunk = await _service.GetByIdAsync(id);
        if (chunk == null) return NotFound();
        return Ok(chunk);
    }

    [HttpPost]
    public async Task<ActionResult<DocumentChunkModel>> Create(DocumentChunkModel model)
    {
        var created = await _service.CreateAsync(model);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
