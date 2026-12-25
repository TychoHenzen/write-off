namespace WriteOff.Core.Sorting;

/// <summary>
/// The tank farm and the strip bench, whose state a survey reads besides the pieces in the boxes, the shredder's
/// output, and the keys and broker the workshop bench names.
/// </summary>
/// <param name="Tanks">The tanks the drain kit pumps into, which the tank farm shows.</param>
/// <param name="Bench">The strip bench, which sends clean material to the bins.</param>
public sealed record Stations(TankFarm Tanks, StripBench Bench)
{
    /// <summary>The key that installs at the workshop bench, as its sign names it.</summary>
    public string UseKey { get; init; } = "use";

    /// <summary>The key that reads a data core on the workshop bench, as its sign names it.</summary>
    public string ReadKey { get; init; } = "read";

    /// <summary>The broker who buys the data cores on the workshop bench, or null where it takes none.</summary>
    public BrokerTerms? Broker { get; init; }

    /// <summary>The hazardous salvage buyers, or null where the bay has no hazmat locker.</summary>
    public HazmatTerms? Hazmat { get; init; }

    /// <summary>What the shredder has sent to the bins, which each bin adds to its pieces.</summary>
    public ShredderStock Shredded { get; init; } = new();
}
