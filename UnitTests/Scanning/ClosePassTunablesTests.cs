using System.Numerics;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

/// <summary>The shipped close pass reads a wreck from within 60 m of its middle.</summary>
public sealed class ClosePassTunablesTests
{
    [Fact]
    public static void Reaches_WithinReach_Reads() =>
        Assert.True(Scanned.Scanner.ClosePass.Reaches(new Vector3(0, 0, 60), Vector3.Zero));

    [Fact]
    public static void Reaches_BeyondReach_DoesNotRead() =>
        Assert.False(Scanned.Scanner.ClosePass.Reaches(new Vector3(0, 0, 61), Vector3.Zero));

    [Fact]
    public static void Reaches_ShuttlesStandoff_Reads()
    {
        var standoff = DataFile.Load<Core.Shuttle.ShuttleTunables>("shuttle.json").Standoff;

        Assert.True(Scanned.Scanner.ClosePass.Reaches(new Vector3(standoff, 0, 0), Vector3.Zero));
    }
}
