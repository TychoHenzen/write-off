using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Generation.Hull;
using SkinRing = WriteOff.Core.Generation.Hull.Station;

namespace WriteOff.UnitTests.Support;

/// <summary>The rings of the skin of a generated hauler, for checks of its shape.</summary>
internal static class SkinRings
{
    /// <summary>The plan of the hauler of <paramref name="seed"/> and the rings of each run of its skin.</summary>
    public static (HullPlan Plan, IReadOnlyList<(SkinRun Run, IReadOnlyList<SkinRing> Rings)> Runs) Of(
        int seed,
        GeneratorTunables? tunables = null)
    {
        var plan = HullPlan.Of(Hauled.Ship(seed), tunables ?? Hauled.Tunables);
        var ctx = Skinning.For(new ShipDraft(plan.Tunables.BoltInset), plan);
        return (plan, [.. SkinRun.Of(plan).Select(run => (run, SkinStations.Of(ctx, run)))]);
    }

    /// <summary>The same tunables with no collar at any joint, so the hull's own slope shows bare.</summary>
    public static GeneratorTunables NoCollars(GeneratorTunables tunables) => tunables with
    {
        Makers = new MakerSetTunables
        {
            HalvorsenYards = Bare(tunables.Makers.HalvorsenYards),
            MeridianKinetic = Bare(tunables.Makers.MeridianKinetic),
            CorvaneHaulage = Bare(tunables.Makers.CorvaneHaulage),
            SatoBrandt = Bare(tunables.Makers.SatoBrandt),
        },
    };

    private static MakerTunables Bare(MakerTunables maker) => maker with { Skin = maker.Skin with { JointScale = 1 } };

    /// <summary>The envelope that the skin of each run of the hauler of <paramref name="seed"/> is cut to.</summary>
    public static IReadOnlyList<(SkinRun Run, SkinEnvelope Envelope)> Envelopes(int seed)
    {
        var plan = HullPlan.Of(Hauled.Ship(seed), Hauled.Tunables);
        var ctx = Skinning.For(new ShipDraft(plan.Tunables.BoltInset), plan);
        return [.. SkinRun.Of(plan).Select(run => (run, SkinEnvelope.Of(ctx, run)))];
    }

    /// <summary>The ring of the skin at <paramref name="z"/>, between the two rings it lies between.</summary>
    public static SkinRing At(IReadOnlyList<SkinRing> rings, float z)
    {
        var from = rings.Zip(rings.Skip(1)).First(pair => pair.First.Z < pair.Second.Z && z <= pair.Second.Z);
        return from.First.Between(from.Second, (z - from.First.Z) / (from.Second.Z - from.First.Z));
    }

    /// <summary>Whether <paramref name="point"/> lies inside the ring, which runs counter-clockwise.</summary>
    public static bool Holds(SkinRing ring, Vector2 point) =>
        Enumerable.Range(0, ring.Count)
            .All(at => Side(ring.Ring[at], ring.Ring[(at + 1) % ring.Count], point) >= -0.001f);

    public static float Width(SkinRing ring) => ring.Ring.Max(corner => corner.X) - ring.Ring.Min(corner => corner.X);

    /// <summary>The angle of each edge of the ring, in degrees, from 0 up to 180.</summary>
    public static IEnumerable<float> Angles(SkinRing ring) =>
        Enumerable.Range(0, ring.Count)
            .Select(at => ring.Ring[(at + 1) % ring.Count] - ring.Ring[at])
            .Select(edge => (MathF.Atan2(edge.Y, edge.X) * 180 / MathF.PI) % 180)
            .Select(angle => angle < 0 ? angle + 180 : angle);

    private static float Side(Vector2 from, Vector2 to, Vector2 point) =>
        ((to.X - from.X) * (point.Y - from.Y)) - ((to.Y - from.Y) * (point.X - from.X));
}
