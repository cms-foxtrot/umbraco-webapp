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
