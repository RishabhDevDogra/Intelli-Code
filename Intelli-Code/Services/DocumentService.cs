using Intelli_Code.Models;
using Intelli_Code.Persistence;
using Pgvector;

namespace Intelli_Code.Services;

public class DocumentService
{
    private readonly AppDbContext _dbContext;
    private readonly EmbeddingService _embeddingService;

    private const int ChunkSize = 500;
    private const int ChunkOverlap = 50;

    public DocumentService(AppDbContext dbContext, EmbeddingService embeddingService)
    {
        _dbContext = dbContext;
        _embeddingService = embeddingService;
    }

    public async Task<int> UploadDocumentAsync(UploadDocumentRequest request)
    {
        var normalizedName = NormalizeDocumentName(request.DocumentName);
        var chunks = ChunkText(request.Content, ChunkSize, ChunkOverlap);
        var saved = 0;

        var existing = _dbContext.DocumentChunks.Where(x => x.DocumentName == normalizedName);
        _dbContext.DocumentChunks.RemoveRange(existing);

        foreach (var chunk in chunks)
        {
            var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk);

            _dbContext.DocumentChunks.Add(new DocumentChunkModel
            {
                Id = Guid.NewGuid(),
                DocumentName = normalizedName,
                Content = chunk,
                Embedding = new Vector(embedding)
            });

            saved++;
        }

        await _dbContext.SaveChangesAsync();
        return saved;
    }

    private static string NormalizeDocumentName(string name)
    {
        return string.IsNullOrWhiteSpace(name) ? "untitled" : name.Trim();
    }

    private static List<string> ChunkText(string text, int chunkSize, int overlap)
    {
        var chunks = new List<string>();
        var start = 0;
        var normalized = text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalized))
        {
            return chunks;
        }

        while (start < normalized.Length)
        {
            var length = Math.Min(chunkSize, normalized.Length - start);
            var end = start + length;

            if (end < normalized.Length)
            {
                var nearestBreak = normalized.LastIndexOfAny([' ', '\n', '\t', '.', ',', ';', ':'], end - 1, length);
                if (nearestBreak > start + 50)
                {
                    end = nearestBreak + 1;
                }
            }

            var chunk = normalized[start..end].Trim();
            if (chunk.Length > 20)
            {
                chunks.Add(chunk);
            }

            if (end >= normalized.Length)
            {
                break;
            }

            start = Math.Max(0, end - overlap);
        }

        return chunks;
    }
}
