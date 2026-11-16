using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace umbraco_webapp.Weather;

/// <summary>
/// Finds the coordinates of a city page. The Location property (Coordinate Picker, FOX-19) is used first;
/// pages that only have the older Latitude and Longitude text fields still work.
/// </summary>
public static class CityCoordinates
{
    public const string LocationAlias = "location";

    public static bool TryGet(IPublishedContent city, out decimal latitude, out decimal longitude) =>
        TryGet(
            city.Value<string>(LocationAlias),
            city.Value<string>("latitude"),
            city.Value<string>("longitude"),
            out latitude,
            out longitude);

    public static bool TryGet(string? location, string? latitudeText, string? longitudeText, out decimal latitude, out decimal longitude) =>
        Coordinates.TryParseLocation(location, out latitude, out longitude)
        || Coordinates.TryParse(latitudeText, longitudeText, out latitude, out longitude);
}
