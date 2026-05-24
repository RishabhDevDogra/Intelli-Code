using Intelli_Code.Models;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Intelli_Code.Services;

public class RagService
{
    private readonly SearchService _searchService;
    private readonly IChatCompletionService _chatService;

    public RagService(SearchService searchService, IChatCompletionService chatService)
    {
        _searchService = searchService;
        _chatService = chatService;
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

        var response = await _chatService.GetChatMessageContentAsync(chatHistory);

        return new AskResponse
        {
            Answer = response.Content ?? "No answer generated.",
            Sources = sources
        };
    }
}
