using WriteOff.Core.Generation.Hull;
using WriteOff.UnitTests.Support;
using Xunit;
using SkinRing = WriteOff.Core.Generation.Hull.Station;

namespace WriteOff.UnitTests.Generation;

/// <summary>A Halvorsen hauler is one long angular hull: gentle ramps between modules and a wedge for a bow.</summary>
public sealed class HullSkinSlopeTests
{
    // An odd seed gives a Halvorsen hauler.
    private static readonly IReadOnlyList<int> Halvorsen = [1, 3, 5, 7, 9, 11];

    private static readonly Func<Cross, float>[] Sides =
        [face => -face.Left, face => face.Right, face => face.Top, face => -face.Bottom];

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAHalvorsenHauler_RampsEveryChangeBetweenModulesOverFiveMetresOrAThirdOfTheShorter()
    {
        foreach (var seed in Halvorsen)
        {
            var (run, envelope) = SkinRings.Envelopes(seed)[0];
            var wanted = Math.Max(5, Shortest(run) / 3);
            var ramps = Sides.SelectMany(side => Ramps(run, envelope, side)).ToList();

            Assert.NotEmpty(ramps);
            Assert.All(ramps, ramp => Assert.True(
                ramp.Along >= wanted - 0.25f,
                $"seed {seed}: a change of {ramp.Change} m at {ramp.At} takes {ramp.Along} m, under {wanted} m"));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Skin_OfAHalvorsenHauler_NarrowsInWidthAndHeightToAWedgeBowOverAtLeastThreeStations()
    {
        foreach (var seed in Halvorsen)
        {
            var (plan, runs) = SkinRings.Of(seed);
            var (run, rings) = runs[0];
            var ahead = rings.Where(ring => ring.Z < run.Rooms[0].Start - plan.Thickness - 0.01f).ToList();
            var midship = rings.MaxBy(SkinRings.Width)!;

            Assert.True(ahead.Count >= 3, $"seed {seed}: {ahead.Count} nose stations");
            Assert.All(ahead.Zip(ahead.Skip(1)), pair => Assert.True(
                SkinRings.Width(pair.First) < SkinRings.Width(pair.Second) && Height(pair.First) < Height(pair.Second),
                $"seed {seed}: the nose does not narrow in width and height"));
            Assert.InRange(SkinRings.Width(ahead[0]) / SkinRings.Width(midship), 0.25f, 0.45f);
            Assert.InRange(Height(ahead[0]) / Height(midship), 0.2f, 0.45f);
        }
    }

    private static float Height(SkinRing ring) => ring.Apex - ring.Ring.Min(corner => corner.Y);

    private static float Shortest(SkinRun run) => run.Rooms.Min(room => room.End - room.Start);

    // Each stretch where the side of the envelope rises or falls, and how many metres of ship it takes. The first and
    // last are cut short by the run's own ends, which the nose and the stern finish, so they are left out.
    private static IEnumerable<Ramp> Ramps(SkinRun run, SkinEnvelope envelope, Func<Cross, float> side)
    {
        const float step = 0.1f;
        var zs = Enumerable.Range(0, (int)(run.Length / step)).Select(at => run.Rooms[0].Start + (at * step)).ToList();
        var reach = zs.Select(z => side(envelope.At(z))).ToList();
        var moves = reach.Zip(reach.Skip(1), (from, to) => Math.Sign(Math.Round(to - from, 4))).ToList();
        var edges = Enumerable.Range(1, moves.Count - 1).Where(at => moves[at] != moves[at - 1])
            .Prepend(0).Append(moves.Count).ToList();

        return edges.Zip(edges.Skip(1), (from, to) => new Ramp(
                Math.Abs(reach[to] - reach[from]), (to - from) * step, zs[from], moves[from]))
            .Skip(1).SkipLast(1)
            .Where(ramp => ramp.Direction != 0 && ramp.Change > 0.05f);
    }

    private readonly record struct Ramp(float Change, float Along, float At, int Direction);
}
