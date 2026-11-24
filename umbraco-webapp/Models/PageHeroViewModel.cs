namespace umbraco_webapp.Models;

public class PageHeroViewModel
{
    public required string Eyebrow { get; init; }

    public required string Title { get; init; }

    public string? ImageUrl { get; init; }

    /// <summary>Optional srcset, so phones download a smaller hero image.</summary>
    public string? ImageSrcSet { get; init; }

    public IReadOnlyList<BreadcrumbItem> Breadcrumbs { get; init; } = [];
}
