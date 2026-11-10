using System.Text.Json.Serialization;

namespace umbraco_webapp.Weather;

/// <summary>The part of the Open-Meteo forecast response that the site uses.</summary>
public class OpenMeteoResponse
{
    [JsonPropertyName("current")]
    public OpenMeteoCurrent? Current { get; set; }
}

public class OpenMeteoCurrent
{
    /// <summary>Local time of the measurement, e.g. "2026-11-10T21:30".</summary>
    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public double? Temperature { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double? WindSpeed { get; set; }

    [JsonPropertyName("weather_code")]
    public int? WeatherCode { get; set; }

    /// <summary>1 during daylight, 0 at night.</summary>
    [JsonPropertyName("is_day")]
    public int? IsDay { get; set; }
}
