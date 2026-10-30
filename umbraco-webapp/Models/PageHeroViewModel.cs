namespace umbraco_webapp.Models;

public class PageHeroViewModel
{
    public required string Eyebrow { get; init; }

    public required string Title { get; init; }

    public string? ImageUrl { get; init; }

    public IReadOnlyList<BreadcrumbItem> Breadcrumbs { get; init; } = [];
}
