using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Bay;

public sealed class JawsLayoutTests
{
    private static readonly JawsLayout Jaws = new() { Width = 2, Length = 4, CheekThickness = 0.5f };

    private static readonly Box Keel = new(new Vector3(1, -4, 3), new Vector3(1, 2, 20));

    [Fact]
    public static void Clamp_KeelAboveTheFloor_PedestalFromFloorToKeelAndACheekEachSide() =>
        Assert.Equal(
            [
                new Box(new(1, -7.5f, 3), new(2, 5, 4)),
                new Box(new(0.25f, -4, 3), new(0.5f, 2, 4)),
                new Box(new(1.75f, -4, 3), new(0.5f, 2, 4)),
            ],
            Jaws.Clamp(Keel, -10));

    [Fact]
    public static void Clamp_KeelReachingTheFloor_Throws() =>
        Assert.Throws<ArgumentException>(() => Jaws.Clamp(Keel, -5));
}
