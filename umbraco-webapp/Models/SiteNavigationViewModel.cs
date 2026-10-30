namespace umbraco_webapp.Models;

public class SiteNavigationViewModel
{
    public required NavigationItem Home { get; init; }

    public required NavigationItem Search { get; init; }

    public IReadOnlyList<NavigationItem> Destinations { get; init; } = [];

    public IEnumerable<NavigationItem> MainLinks => [Home, .. Destinations, Search];
}
