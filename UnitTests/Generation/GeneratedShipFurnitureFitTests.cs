using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>What a room kit stands in a room fits there, clear of the hull, the lines and the other things.</summary>
public sealed class GeneratedShipFurnitureFitTests
{
    // A thing may touch the deck it stands on, but not reach a millimetre into any part.
    private const float Slack = 0.001f;

    [Fact]
    [Trait("Example", "E4")]
    public static void Define_SeedsOneTo200_StandEveryThingClearOfEveryOtherPart()
    {
        var clashes = Enumerable.Range(1, 200).SelectMany(Clashes).ToList();

        Assert.Empty(clashes);
    }

    private static IEnumerable<string> Clashes(int seed)
    {
        var parts = Hauled.Definition(seed).Parts;
        return parts.Where(Furnished.Is).SelectMany(thing => parts
            .Where(other => other.Id != thing.Id)
            .Where(other => Clearances.Gap(Hauled.Bounds(thing), Hauled.Bounds(other)) < -Slack)
            .Select(other => $"seed {seed}: {thing.Id} and {other.Id}"));
    }
}
