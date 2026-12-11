using WriteOff.Core.Scanning;
using Xunit;

namespace WriteOff.UnitTests.Support;

/// <summary>The shipped scanner and the wrecks of the shipped generator, for the tests of the scans.</summary>
internal static class Scanned
{
    public static readonly ScanTunables Scanner = DataFile.Load<ScanTunables>("scanning.json");

    /// <summary>Seeds of both makers, with and without a fire in their past.</summary>
    public static TheoryData<int> Seeds =>
        new(Enumerable.Range(1, 4).Append(Hauled.Burnt).Append(Hauled.Unburnt).Distinct());

    /// <summary>The truths of the hauler of <paramref name="seed"/>.</summary>
    public static Wreck Wreck(int seed) =>
        Core.Scanning.Wreck.Of(Hauled.Ship(seed), Hauled.Definition(seed), Scanner.Hazards);

    /// <summary>A reading of a share of 10%, give or take no less than 1, written in whole steps of 1.</summary>
    public static ReadingTunables Reading(double least) => new() { Share = 0.1, Least = least, Step = 1 };
}
