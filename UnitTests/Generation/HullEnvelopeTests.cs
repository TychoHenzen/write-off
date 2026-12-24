using WriteOff.Core.Generation.Hull;
using WriteOff.UnitTests.Support;
using Xunit;
using SkinRing = WriteOff.Core.Generation.Hull.Station;

namespace WriteOff.UnitTests.Generation;

/// <summary>
/// One envelope wraps a run's modules: it never narrows back between two wider neighbours, and where it changes size
/// it slopes at no more than about thirty degrees, over the narrower module, so no module is a box against the next.
/// </summary>
public sealed class HullEnvelopeTests
{
    private static readonly IReadOnlyList<int> Batch = [.. Enumerable.Range(1, 12)];

    // The steepest slope the issue allows: thirty degrees from the hull's axis.
    private static readonly float Steepest = MathF.Tan(30 * MathF.PI / 180);

    [Fact]
    [Trait("Example", "E9")]
    public static void At_TheBatch_NeverNarrowsBetweenTwoWiderNeighbours()
    {
        Func<Cross, float>[] sides = [face => -face.Left, face => face.Right, face => face.Top, face => -face.Bottom];
        var pinched = Batch.SelectMany(seed => SkinRings.Envelopes(seed).SelectMany(each => sides.SelectMany(
            side => Pinches(each.Run, each.Envelope, side).Select(z => $"seed {seed}: {each.Run.Prefix} at {z}"))));

        Assert.Empty(pinched);
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_SlopesEverySizeChangeAtOrBelowThirtyDegrees()
    {
        var tunables = SkinRings.NoCollars(Hauled.Tunables);
        foreach (var seed in Batch)
        {
            var (plan, runs) = SkinRings.Of(seed, tunables);
            var steep = runs.SelectMany(each => Slopes(each.Rings, each.Run.Rooms[0].Start - plan.Thickness))
                .Where(slope => slope.Change > (Steepest * slope.Along) + 0.001f);

            Assert.Empty(steep.Select(slope => $"seed {seed}: {slope.Change} m in {slope.Along} m at {slope.At}"));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_SpendsEverySlopeInLengthNotAtTheJoint()
    {
        foreach (var seed in Batch)
        {
            var (_, runs) = SkinRings.Of(seed, SkinRings.NoCollars(Hauled.Tunables));
            var (run, rings) = runs[0];
            var joints = run.Rooms.Skip(1).Select(room => room.Start);

            var steps = joints.Where(z => Extents(SkinRings.At(rings, z + 0.02f))
                .Zip(Extents(SkinRings.At(rings, z - 0.02f)))
                .Any(pair => Math.Abs(pair.First - pair.Second) > (Steepest * 0.04f) + 0.001f));

            Assert.Empty(steps.Select(z => $"seed {seed}: a step at {z}"));
        }
    }

    // The places along the run where the side's reach is lower than the lower of the highest reaches either side of it.
    private static IEnumerable<float> Pinches(SkinRun run, SkinEnvelope envelope, Func<Cross, float> side)
    {
        var zs = Enumerable.Range(0, (int)(run.Length * 4)).Select(step => run.Rooms[0].Start + (step / 4f)).ToList();
        var reach = zs.Select(z => side(envelope.At(z))).ToList();
        return zs.Where((_, at) => reach[at] < Math.Min(reach.Take(at + 1).Max(), reach.Skip(at).Max()) - 0.001f);
    }

    // The change of each side of the ring from one ring to the next, with the metres of ship it takes.
    private static IEnumerable<Slope> Slopes(IReadOnlyList<SkinRing> rings, float from) =>
        rings.Zip(rings.Skip(1)).Where(pair => pair.First.Z >= from - 0.001f).Select(pair => new Slope(
            Extents(pair.First).Zip(Extents(pair.Second)).Max(each => Math.Abs(each.First - each.Second)),
            pair.Second.Z - pair.First.Z,
            pair.First.Z));

    private static float[] Extents(SkinRing ring) =>
    [
        ring.Ring.Min(corner => corner.X),
        ring.Ring.Max(corner => corner.X),
        ring.Ring.Min(corner => corner.Y),
        ring.Ring.Max(corner => corner.Y),
    ];

    private readonly record struct Slope(float Change, float Along, float At);
}
