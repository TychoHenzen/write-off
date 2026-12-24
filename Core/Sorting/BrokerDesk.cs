using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Sorting;

/// <summary>The data cores on the workshop bench: what the broker offers for each, and how a player reads one.</summary>
internal static class BrokerDesk
{
    /// <summary>Whether <paramref name="piece"/> is a data core pulled out on its own.</summary>
    public static bool Takes(Piece piece) => piece.Parts.Count == 1 && Computers.IsDataCore(piece.Parts[0]);

    /// <summary>The lines about <paramref name="cores"/> for the bench's sign, in name order.</summary>
    public static IEnumerable<string> Lines(IEnumerable<Piece> cores, WorkshopDesk desk, BrokerTerms broker) =>
        cores.OrderBy(core => core.Name, StringComparer.Ordinal).SelectMany(core => Lines(core, desk, broker));

    private static IEnumerable<string> Lines(Piece core, WorkshopDesk desk, BrokerTerms broker)
    {
        var offer = Wording.Credits(broker.Offer(core.Parts[0]));
        if (core.Parts[0].Opened)
        {
            yield return $"{core.Name}: data core, read. The broker offers {offer}";
            yield break;
        }

        var opened = Wording.Credits(broker.Offer(core.Parts[0] with { Opened = true }));
        yield return $"{core.Name}: data core, sealed. The broker offers {offer}";
        yield return $"Press {desk.ReadKey} to read it, and the broker then offers {opened}";
    }
}
