using WriteOff.Core.Materials;
using Xunit;

namespace WriteOff.UnitTests.Materials;

public sealed class RgbTests
{
    [Fact]
    public static void Parse_Hex_EachByte()
    {
        var colour = Rgb.Parse("#c8423b") ?? default;

        Assert.Equal([200, 66, 59], new int[] { colour.R, colour.G, colour.B });
    }

    [Fact]
    public static void Parse_UpperCase_TheSameColour() => Assert.Equal(new Rgb(200, 66, 59), Rgb.Parse("#C8423B"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("c8423b")]
    [InlineData("#c8423")]
    [InlineData("#c8423bb")]
    [InlineData("c8423bb")]
    [InlineData("#c8423g")]
    [InlineData("#+8423b")]
    public static void Parse_NotHashAndSixHexDigits_Null(string? text) => Assert.Null(Rgb.Parse(text));
}
