using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System.ClientModel;

namespace Intelli_Code.Services;

public class EmbeddingService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly ILogger<EmbeddingService> _logger;
    private const int EmbeddingDimensions = 1536;
    private static volatile bool _remoteEmbeddingsDisabled;
    private static volatile bool _remoteDisabledLogged;

    public EmbeddingService(
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        ILogger<EmbeddingService> logger)
    {
        _embeddingGenerator = embeddingGenerator;
        _logger = logger;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        if (_remoteEmbeddingsDisabled)
        {
            if (!_remoteDisabledLogged)
            {
                _logger.LogWarning("Remote embeddings are disabled for this app run. Using deterministic local embeddings.");
                _remoteDisabledLogged = true;
            }
            return GenerateDeterministicEmbedding(text);
        }

        try
        {
            var results = await _embeddingGenerator.GenerateAsync([text]);
            return results[0].Vector.ToArray();
        }
        catch (ClientResultException ex) when (ex.Status == 404)
        {
            _remoteEmbeddingsDisabled = true;
            if (!_remoteDisabledLogged)
            {
                _logger.LogWarning(
                    ex,
                    "Remote embedding endpoint/model was not found (404). Disabling remote embeddings for this app run.");
                _remoteDisabledLogged = true;
            }
            return GenerateDeterministicEmbedding(text);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Embedding generation failed. Falling back to local deterministic embeddings.");
            return GenerateDeterministicEmbedding(text);
        }
    }

    private static float[] GenerateDeterministicEmbedding(string text)
    {
        var vector = new float[EmbeddingDimensions];

        if (string.IsNullOrWhiteSpace(text))
        {
            vector[0] = 1f;
            return vector;
        }

        for (var i = 0; i < text.Length; i++)
        {
            var c = char.ToLowerInvariant(text[i]);
            var idx = ((c * 31) + i) % EmbeddingDimensions;
            vector[idx] += 1f;
        }

        var norm = MathF.Sqrt(vector.Sum(x => x * x));
        if (norm <= 0f)
        {
            vector[0] = 1f;
            return vector;
        }

        for (var i = 0; i < vector.Length; i++)
        {
            vector[i] /= norm;
        }

        return vector;
    }
}
