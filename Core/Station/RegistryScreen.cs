using WriteOff.Core.Generation;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Station;

/// <summary>
/// The words on the station terminal's screen: the ship in the jaws, and the relay's public registry's entry for each
/// serial plate it carries.
/// </summary>
public static class RegistryScreen
{
    /// <summary>The screen's words when the jaws hold no ship.</summary>
    public const string Empty = "REGISTRY\nNo ship in the jaws.";

    /// <summary>The screen's words for the ship <paramref name="ship"/> in the jaws, or <see cref="Empty"/>.</summary>
    public static string Of(ShipDefinition? ship)
    {
        if (ship is null)
        {
            return Empty;
        }

        var plates = ship.Parts.Where(part => part.Id.EndsWith(SerialPlates.IdEnd, StringComparison.Ordinal)).ToList();
        var lines = plates.Count == 0
            ? ["No serial plate on this ship."]
            : plates.Select(plate => $"{Label(plate)}: {plate.Registry}");
        return string.Join("\n", ["REGISTRY", $"In the jaws: {ship.Name}", .. lines]);
    }

    // The place a plate is bolted to, then "plate", such as "Hull plate" for hull-serial-plate.
    private static string Label(PartDefinition plate) =>
        Wording.Capitalised(plate.Id[..^SerialPlates.IdEnd.Length]) + " plate";
}
