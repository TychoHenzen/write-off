using System.Numerics;
using WriteOff.Core.Generation.Hull;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>A closed, tapered stern covers the drive.</summary>
public sealed class HullSternTests
{
    private static readonly IReadOnlyList<int> Batch = [.. Enumerable.Range(1, 12)];

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_ClosesEveryRunWithASternSmallerThanItsHull()
    {
        foreach (var seed in Batch)
        {
            var definition = Hauled.Definition(seed);
            foreach (var (run, rings) in SkinRings.Of(seed).Runs)
            {
                var plates = Stern(definition, run);

                Assert.Equal(rings[^1].Count, plates.Count);
                Assert.All(plates, plate => Assert.Equal(rings[^1].Z, plate.Slab!.Corners.Max(each => each.Z), 0.01f));
                Assert.True(SkinRings.Width(rings[^1]) < SkinRings.Width(rings[^2]), $"seed {seed}: the stern is open");
            }
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_CoversEveryEngineInTheSkin()
    {
        foreach (var seed in Batch)
        {
            var (_, runs) = SkinRings.Of(seed);
            foreach (var engine in Hauled.Definition(seed).Parts.Where(part => part.Look == "drive"))
            {
                var covered = runs.Any(run => Corners(engine).All(corner =>
                    run.Rings[0].Z < corner.Z && corner.Z < run.Rings[^1].Z
                    && SkinRings.Holds(SkinRings.At(run.Rings, corner.Z), new Vector2(corner.X, corner.Y))));

                Assert.True(covered, $"seed {seed}: {engine.Id} is not inside the skin");
            }
        }
    }

    private static IReadOnlyList<PartDefinition> Stern(ShipDefinition definition, SkinRun run) =>
        [.. definition.Parts.Where(part => part.Id.StartsWith($"{run.Stern}-", StringComparison.Ordinal))];

    private static IEnumerable<Vector3> Corners(PartDefinition part) =>
        new[] { -1, 1 }.SelectMany(x => new[] { -1, 1 }.SelectMany(y => new[] { -1, 1 }.Select(z =>
            part.Center + (part.Size * new Vector3(x, y, z) / 2))));
}
