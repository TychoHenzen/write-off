using System.Numerics;
using WriteOff.Core.Bay;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped beams file loads, and its numbers fit the hauler the bay starts with.</summary>
public sealed class BeamsFileTests
{
    private static readonly TractorPush Beams = DataFile.Load<TractorPush>("beams.json");

    private static readonly ShipDefinition Hauler = DataFile.Load<ShipDefinition>("hauler.json");

    // A piece cut free at rest already lies at the hull, where the beams bring a drifting piece back to rest, so they
    // leave it there.
    [Fact]
    [Trait("Example", "E3")]
    public static void BeamsJson_EveryPartOfTheHaulerFreedAtRest_LeftWhereItIs()
    {
        var keel = Hauler.Parts.Single(part => part.Id == Hauler.Keel).Center;

        var pushed = Hauler.Parts
            .Where(part => Beams.PushOn(keel, part.Center, Vector3.Zero) != Vector3.Zero)
            .Select(part => part.Id);

        Assert.Empty(pushed);
    }
}
