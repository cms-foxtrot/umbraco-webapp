using System.Globalization;

namespace umbraco_webapp.Weather;

/// <summary>Reads the latitude and longitude that editors enter as text on a CityPage.</summary>
public static class Coordinates
{
    /// <summary>Accepts both "57.7089" and "57,7089". Returns false if a value is missing or out of range.</summary>
    public static bool TryParse(string? latitudeText, string? longitudeText, out decimal latitude, out decimal longitude)
    {
        var hasLatitude = TryParseValue(latitudeText, 90, out latitude);
        var hasLongitude = TryParseValue(longitudeText, 180, out longitude);

        return hasLatitude && hasLongitude;
    }

    /// <summary>
    /// Reads the value saved by the Coordinate Picker: "latitude,longitude" with dots, for example "59.3293,18.0686".
    /// Returns false if the value is missing, malformed or out of range.
    /// </summary>
    public static bool TryParseLocation(string? location, out decimal latitude, out decimal longitude)
    {
        latitude = 0;
        longitude = 0;

        var parts = location?.Split(',');

        return parts?.Length == 2 && TryParse(parts[0], parts[1], out latitude, out longitude);
    }

    private static bool TryParseValue(string? text, decimal maxAbsolute, out decimal value)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        return decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && Math.Abs(value) <= maxAbsolute;
    }
}
