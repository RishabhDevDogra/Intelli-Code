using Intelli_Code.Models;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Intelli_Code.Services;

public class RagService
{
    private readonly SearchService _searchService;
    private readonly IChatCompletionService _chatService;
    private readonly ILogger<RagService> _logger;

    public RagService(
        SearchService searchService,
        IChatCompletionService chatService,
        ILogger<RagService> logger)
    {
        _searchService = searchService;
        _chatService = chatService;
        _logger = logger;
    }

    public async Task<AskResponse> AskAsync(AskRequest request)
    {
        var sources = await _searchService.SearchAsync(request.Question, request.TopK);

        var context = string.Join("\n\n", sources.Select((s, i) =>
            $"[{i + 1}] ({s.DocumentName})\n{s.Content}"));

        var chatHistory = new ChatHistory();
        chatHistory.AddSystemMessage(
            "You are a helpful assistant. Answer the user's question based only on the provided context. " +
            "If the answer is not in the context, say you don't know.");
        chatHistory.AddUserMessage(
            $"Context:\n{context}\n\nQuestion: {request.Question}");

        try
        {
            var response = await _chatService.GetChatMessageContentAsync(chatHistory);

            return new AskResponse
            {
                Answer = response.Content ?? "No answer generated.",
                Sources = sources
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Chat completion failed. Returning extractive fallback answer.");

            return new AskResponse
            {
                Answer = BuildFallbackAnswer(request.Question, sources),
                Sources = sources
            };
        }
    }

    private static string BuildFallbackAnswer(string question, List<SearchResult> sources)
    {
        if (sources.Count == 0)
        {
            return "No matching context was found in stored documents.";
        }

        var questionTerms = ExtractTerms(question);
        var top = sources
            .OrderByDescending(s => LexicalScore(s.Content, questionTerms))
            .ThenByDescending(s => s.Score)
            .First();

        return $"Model response is currently unavailable, but based on your stored content:\n\n{top.Content}";
    }

    private static HashSet<string> ExtractTerms(string text)
    {
        return text
            .ToLowerInvariant()
            .Split([' ', '\n', '\r', '\t', '.', ',', ';', ':', '!', '?', '-', '"', '\'', '(', ')'], StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length > 2)
            .ToHashSet();
    }

    private static int LexicalScore(string content, HashSet<string> questionTerms)
    {
        if (questionTerms.Count == 0)
        {
            return 0;
        }

        var words = content
            .ToLowerInvariant()
            .Split([' ', '\n', '\r', '\t', '.', ',', ';', ':', '!', '?', '-', '"', '\'', '(', ')'], StringSplitOptions.RemoveEmptyEntries);

        var score = 0;
        foreach (var w in words)
        {
            if (questionTerms.Contains(w))
            {
                score++;
            }
        }

        return score;
    }
}
