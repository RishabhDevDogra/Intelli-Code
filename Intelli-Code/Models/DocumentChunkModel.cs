using Pgvector;

namespace Intelli_Code.Models;

public class DocumentChunkModel
{
    public Guid Id { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Vector Embedding { get; set; } = default!;
}

