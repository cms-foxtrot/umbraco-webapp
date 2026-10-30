namespace umbraco_webapp.Models;

/// <summary>
/// A linked card with an image, label, title and text. <see cref="Variant"/> picks the
/// CSS class prefix, e.g. "attraction" renders .attraction-card.
/// </summary>
public class CardViewModel
{
    public required string Variant { get; init; }

    public required string Url { get; init; }

    public required string Label { get; init; }

    public required string Title { get; init; }

    public string? ImageUrl { get; init; }

    public string? Subtitle { get; init; }

    public string? Text { get; init; }

    public string LinkText { get; init; } = "Read more ↗";
}
