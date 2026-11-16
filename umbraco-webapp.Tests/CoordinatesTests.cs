using umbraco_webapp.Weather;

namespace umbraco_webapp.Tests;

public class CoordinatesTests
{
    [Fact]
    public void TryParseLocation_reads_latitude_and_longitude()
    {
        var ok = Coordinates.TryParseLocation("59.3293,18.0686", out var latitude, out var longitude);

        Assert.True(ok);
        Assert.Equal(59.3293m, latitude);
        Assert.Equal(18.0686m, longitude);
    }

    [Fact]
    public void TryParseLocation_ignores_spaces_and_accepts_negative_values()
    {
        var ok = Coordinates.TryParseLocation(" -33.86 , 151.2 ", out var latitude, out var longitude);

        Assert.True(ok);
        Assert.Equal(-33.86m, latitude);
        Assert.Equal(151.2m, longitude);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("59.3")]
    [InlineData("95,10")]
    [InlineData("10,190")]
    [InlineData("1,2,3")]
    [InlineData("59.3,")]
    public void TryParseLocation_rejects_missing_or_invalid_values(string? location)
    {
        Assert.False(Coordinates.TryParseLocation(location, out _, out _));
    }

    [Fact]
    public void TryParse_still_accepts_a_decimal_comma()
    {
        var ok = Coordinates.TryParse("59,3293", "18,0686", out var latitude, out var longitude);

        Assert.True(ok);
        Assert.Equal(59.3293m, latitude);
        Assert.Equal(18.0686m, longitude);
    }
}
