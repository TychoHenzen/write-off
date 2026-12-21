using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Generation;

public sealed class ContactTests
{
    private const float Inset = 0.5f;

    private static readonly Vector3 Middle = new(0, 0, 3);

    [Theory]
    [InlineData(1f)]
    [InlineData(1.000001f)]
    [InlineData(1.019f)]
    [InlineData(1.179f)]
    public static void Spread_PatchTwiceTheInsetLong_GivesItsMiddleAlone(float length)
    {
        var patch = new Box(Middle, new Vector3(0, 0, length));

        var places = Contact.Spread(patch, Inset);

        Assert.Equal([Middle], places);
    }

    [Fact]
    public static void Spread_PatchJustLongEnoughForTwoMarkers_GivesTwoPlaces() =>
        Assert.Equal(2, Contact.Spread(new Box(Middle, new Vector3(0, 0, 1.19f)), Inset).Count);

    [Fact]
    public static void Spread_PatchLongerThanTwiceTheInset_GivesAPlaceInFromEachEnd()
    {
        var patch = new Box(Middle, new Vector3(0, 0, 2));

        var places = Contact.Spread(patch, Inset);

        Assert.Equal([new Vector3(0, 0, 2.5f), new Vector3(0, 0, 3.5f)], places);
    }
}
