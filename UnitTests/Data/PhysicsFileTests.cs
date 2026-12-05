using WriteOff.Core.Physics;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped physics file loads, and its cap leaves every hauler the bay may start with alone.</summary>
public sealed class PhysicsFileTests
{
    [Theory]
    [MemberData(nameof(Haulers.All), MemberType = typeof(Haulers))]
    public static void PhysicsJson_Loads_CapAboveTheHaulersPartCount(string name)
    {
        var physics = DataFile.Load<PhysicsTunables>("physics.json");
        var parts = Haulers.Graph(name).Parts.Count;

        Assert.True(physics.ActiveBodyCap > parts, $"The hauler has {parts} parts.");
    }
}
