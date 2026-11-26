namespace umbraco_webapp.Models;

public class SiteNavigationViewModel
{
    public required NavigationItem Home { get; init; }

    public required NavigationItem Search { get; init; }

    public required NavigationItem Contact { get; init; }

    public IReadOnlyList<NavigationItem> Destinations { get; init; } = [];

    /// <summary>Only filled when the site is published in more than one language.</summary>
    public IReadOnlyList<LanguageLink> Languages { get; init; } = [];

    public IEnumerable<NavigationItem> MainLinks => [Home, .. Destinations, Search, Contact];
}
