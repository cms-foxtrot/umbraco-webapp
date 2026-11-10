using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.BackgroundJobs;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace umbraco_webapp.Weather;

/// <summary>
/// Refreshes the cached weather for every published city every 30 minutes,
/// so visitors see up-to-date weather without waiting for the API.
/// </summary>
public class WeatherRefreshJob : IDistributedBackgroundJob
{
    private readonly IUmbracoContextFactory _umbracoContextFactory;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly IVariationContextAccessor _variationContextAccessor;
    private readonly ILanguageService _languageService;
    private readonly IWeatherService _weatherService;
    private readonly ILogger<WeatherRefreshJob> _logger;

    public WeatherRefreshJob(
        IUmbracoContextFactory umbracoContextFactory,
        IServiceScopeFactory serviceScopeFactory,
        IVariationContextAccessor variationContextAccessor,
        ILanguageService languageService,
        IWeatherService weatherService,
        ILogger<WeatherRefreshJob> logger)
    {
        _umbracoContextFactory = umbracoContextFactory;
        _serviceScopeFactory = serviceScopeFactory;
        _variationContextAccessor = variationContextAccessor;
        _languageService = languageService;
        _weatherService = weatherService;
        _logger = logger;
    }

    public string Name => "Explore Sweden: refresh city weather";

    public TimeSpan Period => TimeSpan.FromMinutes(30);

    public async Task ExecuteAsync()
    {
        var cities = new List<(decimal Latitude, decimal Longitude)>();
        var defaultCulture = await _languageService.GetDefaultIsoCodeAsync();

        // A background job has no web request, so it needs its own Umbraco context and a language
        // to read the published pages (they vary by culture; the coordinates are the same in every language).
        _variationContextAccessor.VariationContext = new VariationContext(defaultCulture);

        using (_umbracoContextFactory.EnsureUmbracoContext())
        using (var scope = _serviceScopeFactory.CreateScope())
        {
            var contentQuery = scope.ServiceProvider.GetRequiredService<IPublishedContentQuery>();
            var cityPages = contentQuery.ContentAtRoot().SelectMany(root => root.DescendantsOrSelf<CityPage>());

            foreach (var city in cityPages)
            {
                if (Coordinates.TryParse(city.Latitude, city.Longitude, out var latitude, out var longitude))
                {
                    cities.Add((latitude, longitude));
                }
            }
        }

        var refreshed = 0;

        foreach (var city in cities)
        {
            if (await _weatherService.RefreshAsync(city.Latitude, city.Longitude) != null)
            {
                refreshed++;
            }
        }

        _logger.LogInformation("Weather refreshed for {Refreshed} of {Total} cities", refreshed, cities.Count);
    }
}
