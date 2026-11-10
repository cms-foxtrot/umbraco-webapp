using Microsoft.AspNetCore.Mvc;
using umbraco_webapp.Weather;

namespace umbraco_webapp.ViewComponents;

/// <summary>Shows the current weather for a city. Used on CityPage as <c>@await Component.InvokeAsync("CityWeather", ...)</c>.</summary>
public class CityWeatherViewComponent : ViewComponent
{
    private readonly IWeatherService _weatherService;

    public CityWeatherViewComponent(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    public async Task<IViewComponentResult> InvokeAsync(decimal latitude, decimal longitude)
    {
        var weather = await _weatherService.GetCurrentAsync(latitude, longitude, HttpContext.RequestAborted);
        return View(weather);
    }
}
