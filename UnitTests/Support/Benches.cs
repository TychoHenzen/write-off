using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// A ship for the strip bench's tests: a keel, and free parts of ferrous and light alloy that can be put on the bench
/// of <see cref="Drops"/> at x 20. The panel is 12 kg ferrous and 48 kg light alloy, so the bench takes 7 s on it.
/// </summary>
internal static class Benches
{
    public static readonly Part Panel = Drops.Part("panel", 12, 48);

    /// <summary>The keel, <see cref="Panel"/>, and each of <paramref name="free"/>.</summary>
    public static StructureGraph Ship(params Part[] free) =>
        new(new PartId("keel"), [Drops.Part("keel", 500, 0), Panel, .. free], []);

    /// <summary>The free piece of <paramref name="part"/> in <paramref name="ship"/>, centred at x.</summary>
    public static LoosePiece At(StructureGraph ship, string part, float x) =>
        new(ship.PieceOf(new PartId(part)), new Vector3(x, 0, 0));

    /// <summary>A new bench that has worked <paramref name="seconds"/> on the panel.</summary>
    public static StripBench Working(float seconds)
    {
        var bench = new StripBench(Drops.Rules);
        var ship = Ship();
        bench.Step(ship, [At(ship, "panel", 20)], seconds);
        return bench;
    }

    /// <summary>
    /// The hauler's wall panel panel-port-1a: 60 kg, of 48 kg light alloy, 6 kg insulation foam, 4 kg copper and 2 kg
    /// ferrous, so the bench of <see cref="Drops"/> takes 7 s on it.
    /// </summary>
    public static Part PortPanel { get; } = Drops.Part("panel-port-1a", 2, 48) with
    {
        Composition =
        [
            MaterialMass.Of(Streams.LightAlloy, 48),
            MaterialMass.Of(Streams.InsulationFoam, 6),
            MaterialMass.Of(Streams.Copper, 4),
            MaterialMass.Of(Streams.Ferrous, 2),
        ],
    };

    /// <summary>The keel and <see cref="PortPanel"/> as a flat plate 1 m square, which the lance can slice.</summary>
    public static StructureGraph Plated { get; } = new StructureGraph(
        new PartId("keel"),
        [
            Drops.Part("keel", 500, 0),
            PortPanel with
            {
                Kind = PartKind.Plate,
                Shape = Prism.FromBox(Vector3.Zero, new Vector3(1, 0.1f, 1)),
            },
        ],
        []);

    /// <summary>The ship once a new bench has stripped <paramref name="part"/> of <paramref name="ship"/>.</summary>
    public static Stripped Strip(StructureGraph ship, PartId part) =>
        new StripBench(Drops.Rules).Step(ship, [At(ship, part.Value, 20)], 100)!;

    /// <summary>A part with fluid in it, which the bench refuses until it is drained.</summary>
    public static Part Tank { get; } = Drops.Part("tank", 30, 10) with { Fluids = [FluidMass.Of(Tanks.Fuel, 5)] };
}
