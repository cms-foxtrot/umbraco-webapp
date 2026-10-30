using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;
using umbraco_webapp.Models;

namespace umbraco_webapp.ViewComponents;

/// <summary>
/// Builds the header and footer navigation from published content, so new
/// city pages appear in the menu without code changes.
/// </summary>
public class SiteNavigationViewComponent : ViewComponent
{
    private const string SearchPath = "/search";

    private readonly IPublishedContentQuery _contentQuery;
    private readonly IUmbracoContextAccessor _umbracoContextAccessor;

    public SiteNavigationViewComponent(
        IPublishedContentQuery contentQuery,
        IUmbracoContextAccessor umbracoContextAccessor)
    {
        _contentQuery = contentQuery;
        _umbracoContextAccessor = umbracoContextAccessor;
    }

    public IViewComponentResult Invoke(string view = "Header")
    {
        var home = _contentQuery.ContentAtRoot().OfType<HomePage>().FirstOrDefault();
        var current = _umbracoContextAccessor.TryGetUmbracoContext(out var umbracoContext)
            ? umbracoContext.PublishedRequest?.PublishedContent
            : null;
        var currentPath = current?.Path.Split(',') ?? [];
        var isSearch = HttpContext.Request.Path.StartsWithSegments(SearchPath, StringComparison.OrdinalIgnoreCase);

        var destinations = home?.Children<CityPage>()?
            .Select(city => CreateItem(
                string.IsNullOrWhiteSpace(city.CityTitle) ? city.Name : city.CityTitle,
                city,
                current,
                currentPath))
            .ToList() ?? [];

        var model = new SiteNavigationViewModel
        {
            Home = home == null
                ? new NavigationItem("Home", "/", false, false)
                : new NavigationItem("Home", home.Url(), current?.Id == home.Id, current?.Id == home.Id),
            Destinations = destinations,
            Search = new NavigationItem("Search", SearchPath, isSearch, isSearch)
        };

        return View(view, model);
    }

    // A city link is active on the city itself and on all of its attractions.
    private static NavigationItem CreateItem(string title, IPublishedContent page, IPublishedContent? current, string[] currentPath) =>
        new(title, page.Url(), current?.Id == page.Id, currentPath.Contains(page.Id.ToString()));
}
