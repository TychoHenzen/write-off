using WriteOff.Core.Generation;

namespace WriteOff.Core.Story;

/// <summary>
/// What a fragment asks of the wreck that holds it. A value left out asks nothing, so only the facts that the words
/// of the fragment depend on are listed.
/// </summary>
public sealed record FragmentNeeds
{
    /// <summary>The maker that built the ship, or null for any.</summary>
    public ShipMaker? Maker { get; init; }

    /// <summary>The era the ship comes from, or null for any.</summary>
    public ShipEra? Era { get; init; }

    /// <summary>Whether the ship had a fire in its service life, or null for either.</summary>
    public bool? Fire { get; init; }

    /// <summary>Whether the crew launched at least one escape pod, or null for either.</summary>
    public bool? PodLaunched { get; init; }

    /// <summary>Whether <paramref name="ship"/> is one the fragment's words can be true of.</summary>
    public bool Fits(GeneratedShip ship) =>
        Agrees(Maker, ship.Stats.Maker)
        && Agrees(Era, ship.Stats.Era)
        && Agrees(Fire, ship.History.Any(served => served.Kind == ServiceEventKind.Fire))
        && Agrees(PodLaunched, ship.Escape.AnyLaunched);

    private static bool Agrees<T>(T? wanted, T actual)
        where T : struct => wanted is null || wanted.Value.Equals(actual);
}
