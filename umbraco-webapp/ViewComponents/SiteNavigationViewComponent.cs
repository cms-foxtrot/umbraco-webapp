using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;
using umbraco_webapp.Localization;
using umbraco_webapp.Models;

namespace umbraco_webapp.ViewComponents;

/// <summary>
/// Builds the header and footer navigation from published content, so new
/// city pages appear in the menu without code changes.
/// </summary>
public class SiteNavigationViewComponent : ViewComponent
{
    private const string SearchSegment = "search";

    private readonly IPublishedContentQuery _contentQuery;
    private readonly IUmbracoContextAccessor _umbracoContextAccessor;
    private readonly ILanguageService _languageService;
    private readonly SiteText _text;

    public SiteNavigationViewComponent(
        IPublishedContentQuery contentQuery,
        IUmbracoContextAccessor umbracoContextAccessor,
        ILanguageService languageService,
        SiteText text)
    {
        _contentQuery = contentQuery;
        _umbracoContextAccessor = umbracoContextAccessor;
        _languageService = languageService;
        _text = text;
    }

    public async Task<IViewComponentResult> InvokeAsync(string view = "Header")
    {
        var home = _contentQuery.ContentAtRoot().OfType<HomePage>().FirstOrDefault();
        var current = _umbracoContextAccessor.TryGetUmbracoContext(out var umbracoContext)
            ? umbracoContext.PublishedRequest?.PublishedContent
            : null;
        var currentPath = current?.Path.Split(',') ?? [];
        var isSearch = current == null && HttpContext.Request.Path.Value?.TrimEnd('/')
            .EndsWith("/" + SearchSegment, StringComparison.OrdinalIgnoreCase) == true;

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
                ? new NavigationItem(_text["Nav.Home"], "/", false, false)
                : new NavigationItem(_text["Nav.Home"], home.Url(), current?.Id == home.Id, current?.Id == home.Id),
            Destinations = destinations,
            Search = new NavigationItem(_text["Nav.Search"], SearchUrl(home, _text.Culture), isSearch, isSearch),
            Languages = home == null ? [] : await GetLanguagesAsync(home, current, isSearch)
        };

        return View(view, model);
    }

    // A city link is active on the city itself and on all of its attractions.
    private static NavigationItem CreateItem(string title, IPublishedContent page, IPublishedContent? current, string[] currentPath) =>
        new(title, page.Url(), current?.Id == page.Id, currentPath.Contains(page.Id.ToString()));

    // Links to the same page in each language. Falls back to that language's homepage
    // when the current page is not published in it.
    private async Task<IReadOnlyList<LanguageLink>> GetLanguagesAsync(HomePage home, IPublishedContent? current, bool isSearch)
    {
        var languages = (await _languageService.GetAllAsync())
            .Where(language => home.Cultures.ContainsKey(language.IsoCode))
            .ToList();

        if (languages.Count < 2)
        {
            return [];
        }

        var query = HttpContext.Request.Query["q"].ToString();

        return languages
            .Select(language =>
            {
                var url = isSearch
                    ? SearchUrl(home, language.IsoCode) + (query.Length > 0 ? "?q=" + Uri.EscapeDataString(query) : string.Empty)
                    : current != null && current.Cultures.ContainsKey(language.IsoCode)
                        ? current.Url(culture: language.IsoCode)
                        : home.Url(culture: language.IsoCode);
                var culture = CultureInfo.GetCultureInfo(language.IsoCode);

                return new LanguageLink(
                    culture.TwoLetterISOLanguageName.ToUpperInvariant(),
                    culture.TextInfo.ToTitleCase(culture.NativeName),
                    language.IsoCode,
                    url,
                    language.IsoCode.Equals(_text.Culture, StringComparison.OrdinalIgnoreCase));
            })
            .ToList();
    }

    // The search page sits next to the homepage of each language: "/search", "/sv/search".
    private static string SearchUrl(HomePage? home, string culture)
    {
        var homeUrl = home?.Url(culture: culture) ?? "/";
        return (homeUrl.StartsWith('/') ? homeUrl.TrimEnd('/') : string.Empty) + "/" + SearchSegment;
    }
}
