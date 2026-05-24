using Microsoft.Extensions.AI;

namespace Intelli_Code.Services;

public class EmbeddingService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;

    public EmbeddingService(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
    {
        _embeddingGenerator = embeddingGenerator;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var results = await _embeddingGenerator.GenerateAsync([text]);
        return results[0].Vector.ToArray();
    }
}
