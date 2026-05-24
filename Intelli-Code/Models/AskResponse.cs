namespace Intelli_Code.Models;

public class AskResponse
{
    public string Answer { get; set; } = string.Empty;
    public List<SearchResult> Sources { get; set; } = new();
}
