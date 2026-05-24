using Intelli_Code.Models;
using Intelli_Code.Persistence;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace Intelli_Code.Services;

public class SearchService
{
    private readonly AppDbContext _dbContext;
    private readonly EmbeddingService _embeddingService;

    public SearchService(AppDbContext dbContext, EmbeddingService embeddingService)
    {
        _dbContext = dbContext;
        _embeddingService = embeddingService;
    }

    public async Task<List<SearchResult>> SearchAsync(string query, int topK = 5)
    {
        var queryEmbedding = await _embeddingService.GenerateEmbeddingAsync(query);
        var queryVector = new Vector(queryEmbedding);

        var results = await _dbContext.DocumentChunks
            .OrderBy(x => x.Embedding.CosineDistance(queryVector))
            .Take(topK)
            .Select(x => new SearchResult
            {
                DocumentName = x.DocumentName,
                Content = x.Content,
                Score = 1 - (double)x.Embedding.CosineDistance(queryVector)
            })
            .ToListAsync();

        return results;
    }
}
