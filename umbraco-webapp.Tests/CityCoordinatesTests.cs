using umbraco_webapp.Weather;

namespace umbraco_webapp.Tests;

public class CityCoordinatesTests
{
    [Fact]
    public void TryGet_prefers_the_location_from_the_picker()
    {
        var ok = CityCoordinates.TryGet("57.7089,11.9746", "59.3293", "18.0686", out var latitude, out var longitude);

        Assert.True(ok);
        Assert.Equal(57.7089m, latitude);
        Assert.Equal(11.9746m, longitude);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a location")]
    public void TryGet_falls_back_to_the_old_latitude_and_longitude_fields(string? location)
    {
        var ok = CityCoordinates.TryGet(location, "59.3293", "18.0686", out var latitude, out var longitude);

        Assert.True(ok);
        Assert.Equal(59.3293m, latitude);
        Assert.Equal(18.0686m, longitude);
    }

    [Fact]
    public void TryGet_returns_false_when_no_coordinates_are_set()
    {
        Assert.False(CityCoordinates.TryGet(null, null, null, out _, out _));
    }
}
