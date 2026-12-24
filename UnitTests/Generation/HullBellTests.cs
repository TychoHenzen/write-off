using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Generation.Hull;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The engine bells stand clear of the closed stern, aft of it, sized from the stern.</summary>
public sealed class HullBellTests
{
    private static readonly IReadOnlyList<int> Batch = [.. Enumerable.Range(1, 12)];

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_StandsEveryBellWhollyAftOfTheSkin()
    {
        foreach (var seed in Batch)
        {
            var definition = Hauled.Definition(seed);
            foreach (var (run, rings) in SkinRings.Of(seed).Runs)
            {
                var bells = Bells(definition, run);

                Assert.All(bells, bell => Assert.True(
                    bell.Slab!.Corners.Min(corner => corner.Z) >= rings[^1].Z - 0.01f,
                    $"seed {seed}: {bell.Id} reaches into the skin"));
            }
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_SizesTheBellExitsFromTheSternSoTheySpanAFifthOfItsHeight()
    {
        foreach (var seed in Batch)
        {
            var definition = Hauled.Definition(seed);
            foreach (var (run, rings) in SkinRings.Of(seed).Runs.Where(each => Bells(definition, each.Run).Any()))
            {
                var corners = Bells(definition, run).SelectMany(bell => bell.Slab!.Corners).ToList();
                var mouths = corners.Where(corner => Math.Abs(corner.Z - corners.Max(each => each.Z)) < 0.01f).ToList();
                var section = rings[^2];

                // ASSUMPTION: a fifth, not half, because a bell is at least 1.2 exit diameters long and the hauler
                // may not pass 80 m. The exits span the stern across its face, so side by side they count by width.
                var span = Math.Max(
                    mouths.Max(corner => corner.X) - mouths.Min(corner => corner.X),
                    mouths.Max(corner => corner.Y) - mouths.Min(corner => corner.Y));
                var height = section.Ring.Max(corner => corner.Y) - section.Ring.Min(corner => corner.Y);

                Assert.True(span >= height * 0.2f - 0.05f, $"seed {seed}: the bells span {span} m of {height} m");
            }
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_SetsEveryBellThroatInsideTheSternPlate()
    {
        foreach (var seed in Batch)
        {
            foreach (var (run, rings) in SkinRings.Of(seed).Runs)
            {
                var mouths = Bells(Hauled.Definition(seed), run).SelectMany(bell => bell.Slab!.Corners)
                    .Where(corner => Math.Abs(corner.Z - rings[^1].Z) < 0.01f);

                Assert.All(mouths, corner => Assert.True(
                    SkinRings.Holds(rings[^1], new Vector2(corner.X, corner.Y)),
                    $"seed {seed}: a bell throat runs past the stern plate"));
            }
        }
    }

    private static IEnumerable<PartDefinition> Bells(ShipDefinition definition, SkinRun run) =>
        definition.Parts.Where(part => part.Slab is not null && run.Rooms.Any(room =>
            part.Id.StartsWith($"{SkinParts.Prefix}bell-{room.Id}-", StringComparison.Ordinal)));
}
