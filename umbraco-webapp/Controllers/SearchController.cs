using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;
using umbraco_webapp.Models;

namespace umbraco_webapp.Controllers;

public class SearchController : Controller
{
    private const int ExcerptLength = 160;

    private static readonly CompareInfo Comparer = CultureInfo.InvariantCulture.CompareInfo;

    private readonly IPublishedContentQuery _contentQuery;
    private readonly ILanguageService _languageService;
    private readonly IVariationContextAccessor _variationContextAccessor;

    public SearchController(
        IPublishedContentQuery contentQuery,
        ILanguageService languageService,
        IVariationContextAccessor variationContextAccessor)
    {
        _contentQuery = contentQuery;
        _languageService = languageService;
        _variationContextAccessor = variationContextAccessor;
    }

    // "/search" searches the default language, "/sv/search" searches Swedish content.
    [HttpGet("search")]
    [HttpGet("{lang:alpha:length(2)}/search")]
    public async Task<IActionResult> Index(string? lang, string? q)
    {
        if (lang != null)
        {
            var language = (await _languageService.GetAllAsync())
                .FirstOrDefault(language => CultureInfo.GetCultureInfo(language.IsoCode).TwoLetterISOLanguageName
                    .Equals(lang, StringComparison.OrdinalIgnoreCase));

            if (language == null)
            {
                return NotFound();
            }

            _variationContextAccessor.VariationContext = new VariationContext(language.IsoCode);
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(language.IsoCode);
        }

        var query = NormalizeQuery(q);

        var model = new SearchViewModel
        {
            Query = query,
            SearchUrl = lang == null ? "/search" : $"/{lang.ToLowerInvariant()}/search",
            Results = query.Length > 0 ? Search(query) : []
        };

        return View(model);
    }

    private List<SearchResult> Search(string query)
    {
        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return _contentQuery.ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf())
            .Select(page => page switch
            {
                CityPage city => new Candidate(
                    "City",
                    TitleOrName(city.CityTitle, city.Name),
                    city.Url(),
                    city.CityDescription,
                    city.CityImage,
                    [city.Name, city.CityTitle, city.CityDescription, city.Highlights]),
                AttractionPage attraction => new Candidate(
                    "Attraction",
                    TitleOrName(attraction.AttractionTitle, attraction.Name),
                    attraction.Url(),
                    attraction.Description,
                    attraction.Image,
                    [attraction.Name, attraction.AttractionTitle, attraction.Description, attraction.Location]),
                _ => null
            })
            .OfType<Candidate>()
            .Where(candidate => terms.All(term => candidate.Fields.Any(field => Contains(field, term))))
            .OrderByDescending(candidate => Contains(candidate.Title, query))
            .ThenBy(candidate => candidate.Type == "City" ? 0 : 1)
            .ThenBy(candidate => candidate.Title)
            .Select(candidate => new SearchResult(
                candidate.Title,
                candidate.Type,
                candidate.Url,
                CreateExcerpt(candidate.Description, terms),
                candidate.Image?.GetCropUrl(width: 640, height: 420)))
            .ToList();
    }

    private static string NormalizeQuery(string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return string.Empty;
        }

        var query = string.Join(' ', q.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        return query.Length > SearchViewModel.MaxQueryLength
            ? query[..SearchViewModel.MaxQueryLength].Trim()
            : query;
    }

    private static string TitleOrName(string? title, string name) =>
        string.IsNullOrWhiteSpace(title) ? name : title;

    private static bool Contains(string? text, string term) =>
        !string.IsNullOrEmpty(text) && Comparer.IndexOf(text, term, CompareOptions.IgnoreCase) >= 0;

    private static string? CreateExcerpt(string? text, string[] terms)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length <= ExcerptLength)
        {
            return text;
        }

        var matchIndex = terms
            .Select(term => Comparer.IndexOf(text, term, CompareOptions.IgnoreCase))
            .Where(index => index >= 0)
            .DefaultIfEmpty(0)
            .Min();

        var start = Math.Max(0, Math.Min(matchIndex - 40, text.Length - ExcerptLength));
        var excerpt = text.Substring(start, ExcerptLength).Trim();

        return (start > 0 ? "…" : string.Empty) + excerpt + (start + ExcerptLength < text.Length ? "…" : string.Empty);
    }

    private sealed record Candidate(
        string Type,
        string Title,
        string Url,
        string? Description,
        MediaWithCrops? Image,
        string?[] Fields);
}
