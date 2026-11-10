namespace umbraco_webapp.Weather;

/// <summary>Current weather for one place, as returned by <see cref="IWeatherService"/>.</summary>
public record WeatherInfo(double Temperature, double WindSpeed, int WeatherCode, bool IsDay, DateTime ObservedAt)
{
    /// <summary>The temperature rounded to whole degrees, without a "-0".</summary>
    public int RoundedTemperature
    {
        get
        {
            var rounded = (int)Math.Round(Temperature, MidpointRounding.AwayFromZero);
            return rounded == 0 ? 0 : rounded;
        }
    }

    /// <summary>The dictionary key for the weather description, based on the WMO weather code.</summary>
    public string ConditionKey => WeatherCode switch
    {
        0 => "Weather.Clear",
        1 or 2 => "Weather.PartlyCloudy",
        3 => "Weather.Cloudy",
        45 or 48 => "Weather.Fog",
        >= 51 and <= 57 => "Weather.Drizzle",
        (>= 61 and <= 67) or (>= 80 and <= 82) => "Weather.Rain",
        (>= 71 and <= 77) or 85 or 86 => "Weather.Snow",
        >= 95 => "Weather.Thunderstorm",
        _ => "Weather.Cloudy"
    };

    public string Icon => ConditionKey switch
    {
        "Weather.Clear" => IsDay ? "☀️" : "🌙",
        "Weather.PartlyCloudy" => "⛅",
        "Weather.Fog" => "🌫️",
        "Weather.Drizzle" => "🌦️",
        "Weather.Rain" => "🌧️",
        "Weather.Snow" => "❄️",
        "Weather.Thunderstorm" => "⛈️",
        _ => "☁️"
    };
}
