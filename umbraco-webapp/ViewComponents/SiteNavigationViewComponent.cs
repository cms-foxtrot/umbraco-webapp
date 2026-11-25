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
    private const string ContactSegment = "contact";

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
        var isSearch = current == null && IsPage(SearchSegment);
        var isContact = current == null && IsPage(ContactSegment);
        var pageSegment = isSearch ? SearchSegment : isContact ? ContactSegment : null;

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
            Search = new NavigationItem(_text["Nav.Search"], PageUrl(home, _text.Culture, SearchSegment), isSearch, isSearch),
            Contact = new NavigationItem(_text["Nav.Contact"], PageUrl(home, _text.Culture, ContactSegment), isContact, isContact),
            Languages = home == null ? [] : await GetLanguagesAsync(home, current, pageSegment)
        };

        return View(view, model);
    }

    // A city link is active on the city itself and on all of its attractions.
    private static NavigationItem CreateItem(string title, IPublishedContent page, IPublishedContent? current, string[] currentPath) =>
        new(title, page.Url(), current?.Id == page.Id, currentPath.Contains(page.Id.ToString()));

    // Links to the same page in each language. Falls back to that language's homepage
    // when the current page is not published in it.
    private async Task<IReadOnlyList<LanguageLink>> GetLanguagesAsync(HomePage home, IPublishedContent? current, string? pageSegment)
    {
        var languages = (await _languageService.GetAllAsync())
            .Where(language => home.Cultures.ContainsKey(language.IsoCode))
            .ToList();

        if (languages.Count < 2)
        {
            return [];
        }

        var query = pageSegment == SearchSegment ? HttpContext.Request.Query["q"].ToString() : string.Empty;

        return languages
            .Select(language =>
            {
                var url = pageSegment != null
                    ? PageUrl(home, language.IsoCode, pageSegment) + (query.Length > 0 ? "?q=" + Uri.EscapeDataString(query) : string.Empty)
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

    private bool IsPage(string segment) =>
        HttpContext.Request.Path.Value?.TrimEnd('/').EndsWith("/" + segment, StringComparison.OrdinalIgnoreCase) == true;

    // The search and contact pages sit next to the homepage of each language: "/search", "/sv/contact".
    private static string PageUrl(HomePage? home, string culture, string segment)
    {
        var homeUrl = home?.Url(culture: culture) ?? "/";
        return (homeUrl.StartsWith('/') ? homeUrl.TrimEnd('/') : string.Empty) + "/" + segment;
    }
}
