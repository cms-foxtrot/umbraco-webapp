using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace umbraco_webapp.Weather;

public interface IWeatherService
{
    /// <summary>Returns the cached weather, or fetches it from Open-Meteo when nothing is cached.</summary>
    Task<WeatherInfo?> GetCurrentAsync(decimal latitude, decimal longitude, CancellationToken cancellationToken = default);

    /// <summary>Fetches new weather from Open-Meteo and stores it in the cache.</summary>
    Task<WeatherInfo?> RefreshAsync(decimal latitude, decimal longitude, CancellationToken cancellationToken = default);
}

/// <summary>
/// Gets the current weather from the free Open-Meteo API (no API key needed).
/// Results are cached, so pages do not call the API on every request.
/// </summary>
public class WeatherService : IWeatherService
{
    public const string HttpClientName = "OpenMeteo";

    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(2);

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(IHttpClientFactory httpClientFactory, IMemoryCache cache, ILogger<WeatherService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    public async Task<WeatherInfo?> GetCurrentAsync(decimal latitude, decimal longitude, CancellationToken cancellationToken = default)
    {
        return _cache.TryGetValue(CacheKey(latitude, longitude), out WeatherInfo? cached)
            ? cached
            : await RefreshAsync(latitude, longitude, cancellationToken);
    }

    public async Task<WeatherInfo?> RefreshAsync(decimal latitude, decimal longitude, CancellationToken cancellationToken = default)
    {
        var cacheKey = CacheKey(latitude, longitude);
        var url = string.Create(
            CultureInfo.InvariantCulture,
            $"v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m,weather_code,wind_speed_10m,is_day&wind_speed_unit=ms&timezone=auto");

        try
        {
            var client = _httpClientFactory.CreateClient(HttpClientName);
            var response = await client.GetFromJsonAsync<OpenMeteoResponse>(url, cancellationToken);
            var current = response?.Current;

            if (current?.Temperature is null || current.WindSpeed is null || current.WeatherCode is null)
            {
                _logger.LogWarning("Open-Meteo returned no current weather for {Latitude}, {Longitude}", latitude, longitude);
                return _cache.Get<WeatherInfo>(cacheKey);
            }

            var observedAt = DateTime.TryParse(current.Time, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
                ? time
                : DateTime.Now;

            var weather = new WeatherInfo(
                current.Temperature.Value,
                current.WindSpeed.Value,
                current.WeatherCode.Value,
                current.IsDay != 0,
                observedAt);
            _cache.Set(cacheKey, weather, CacheDuration);

            return weather;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            // Keep showing the last known weather if the API is temporarily unavailable.
            _logger.LogWarning(exception, "Could not get weather from Open-Meteo for {Latitude}, {Longitude}", latitude, longitude);
            return _cache.Get<WeatherInfo>(cacheKey);
        }
    }

    private static string CacheKey(decimal latitude, decimal longitude) =>
        string.Create(CultureInfo.InvariantCulture, $"weather:{latitude:F4}:{longitude:F4}");
}
