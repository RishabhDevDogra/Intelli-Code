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
        var chunks = ChunkText(request.Content, ChunkSize, ChunkOverlap);
        var saved = 0;

        foreach (var chunk in chunks)
        {
            var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk);

            _dbContext.DocumentChunks.Add(new DocumentChunkModel
            {
                Id = Guid.NewGuid(),
                DocumentName = request.DocumentName,
                Content = chunk,
                Embedding = new Vector(embedding)
            });

            saved++;
        }

        await _dbContext.SaveChangesAsync();
        return saved;
    }

    private static List<string> ChunkText(string text, int chunkSize, int overlap)
    {
        var chunks = new List<string>();
        var start = 0;

        while (start < text.Length)
        {
            var length = Math.Min(chunkSize, text.Length - start);
            chunks.Add(text.Substring(start, length));
            start += chunkSize - overlap;
        }

        return chunks;
    }
}
