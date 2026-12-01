using WriteOff.Core.Physics;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped physics file loads, and its cap leaves the hauler the bay starts with alone.</summary>
public sealed class PhysicsFileTests
{
    [Fact]
    public static void PhysicsJson_Loads_CapAboveTheHaulersPartCount()
    {
        var physics = DataFile.Load<PhysicsTunables>("physics.json");
        var hauler = DataFile.Load<ShipDefinition>("hauler.json");

        Assert.True(physics.ActiveBodyCap > hauler.Parts.Count, $"The hauler has {hauler.Parts.Count} parts.");
    }
}
