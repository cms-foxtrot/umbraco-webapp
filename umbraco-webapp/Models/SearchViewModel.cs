namespace umbraco_webapp.Models;

public class SearchViewModel
{
    public const int MaxQueryLength = 100;

    public string Query { get; init; } = string.Empty;

    public IReadOnlyList<SearchResult> Results { get; init; } = [];

    public bool HasQuery => Query.Length > 0;
}
