namespace umbraco_webapp.Models;

/// <summary>A homepage destination card. Without a <see cref="Url"/> it renders as a placeholder.</summary>
public class DestinationCardViewModel
{
    public string? Url { get; init; }

    public required string Label { get; init; }

    public required string Title { get; init; }

    public string? Text { get; init; }

    public string? ImageUrl { get; init; }

    /// <summary>Fallback background class from explore-sweden.css, used when there is no image.</summary>
    public string? ImageClass { get; init; }
}
