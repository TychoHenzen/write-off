namespace WriteOff.Core.Sorting;

/// <summary>What the workshop bench's sign names: its keys, and the broker who buys the cores laid on it.</summary>
/// <param name="UseKey">The key that installs a battery bank, as the sign names it.</param>
public sealed record WorkshopDesk(string UseKey)
{
    /// <summary>The key that reads a data core, as the sign names it.</summary>
    public string ReadKey { get; init; } = string.Empty;

    /// <summary>The broker's terms, or null where the bench takes no data core.</summary>
    public BrokerTerms? Broker { get; init; }
}
