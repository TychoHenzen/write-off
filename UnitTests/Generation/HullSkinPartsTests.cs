using WriteOff.Core.Generation;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>The skin's parts sit where a spaceship's hull does: bells behind engines, clear of the plating.</summary>
public sealed class HullSkinPartsTests
{
    private static readonly IReadOnlyList<int> Batch = [.. Enumerable.Range(1, 12)];

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_FlaresABellBehindEachEngine()
    {
        foreach (var seed in Batch)
        {
            var definition = Hauled.Definition(seed);
            var engines = definition.Parts.Where(part => part.Look == "drive").ToList();
            var sides = Hauled.Tunables.Makers.For(Hauled.Ship(seed).Stats.Maker).Skin.Bell.Sides;

            Assert.NotEmpty(engines);
            Assert.All(engines, engine => Assert.Equal((sides * 3) + 1, Bell(definition, engine).Count()));
            Assert.All(engines, engine => Assert.All(Bell(definition, engine), slab =>
                Assert.True(slab.Slab!.Corners.Min(corner => corner.Z) >= Rear(engine) - 0.01f)));
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_Seeds_LeaveEveryPlatingBoxAndAirlockClearOfTheSkin()
    {
        foreach (var seed in new[] { 1, 2, 7, 4, 11 })
        {
            var parts = Hauled.Definition(seed).Parts;
            var slabs = parts.Where(part => part.Slab is not null).ToList();
            var boxes = parts.Where(part => part.Slab is null && !IsBolted(part));

            var cut = boxes.Where(box => slabs.Any(slab => SlabHits.Cut(slab, box)));

            Assert.Empty(cut.Select(box => $"seed {seed}: {box.Id}"));
        }
    }

    // The struts stand on the skin and the pod clamps, valves and lines reach across the gap between a pod and its
    // host, through the skin of both, so they are the boxes that meet a slab.
    private static bool IsBolted(PartDefinition part) =>
        SkinParts.Is(part.Id)
        || part.Id.Contains("clamp", StringComparison.Ordinal)
        || part.Id.StartsWith("valve", StringComparison.Ordinal)
        || (part.Id.Contains("pod", StringComparison.Ordinal) && IsLine(part.Id));

    private static bool IsLine(string id) =>
        id.Contains("-feed-", StringComparison.Ordinal) || id.Contains("-pipe-", StringComparison.Ordinal);

    private static float Rear(PartDefinition engine) => engine.Center.Z + (engine.Size.Z / 2);

    private static IEnumerable<PartDefinition> Bell(ShipDefinition definition, PartDefinition engine) =>
        definition.Parts.Where(part => part.Slab is not null)
            .Where(part => part.Id.StartsWith($"{SkinParts.Prefix}bell-{engine.Id}-", StringComparison.Ordinal));
}
