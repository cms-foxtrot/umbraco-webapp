namespace umbraco_webapp.Models;

public class SearchViewModel
{
    public const int MaxQueryLength = 100;

    public string Query { get; init; } = string.Empty;

    /// <summary>The search URL in the current language, e.g. "/search" or "/sv/search".</summary>
    public string SearchUrl { get; init; } = "/search";

    public IReadOnlyList<SearchResult> Results { get; init; } = [];

    public bool HasQuery => Query.Length > 0;
}
