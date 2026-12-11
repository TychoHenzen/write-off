using WriteOff.Core.Readouts;

namespace WriteOff.Core.Shuttle;

/// <summary>The shuttle's trips: boarding it in the bay, launching it into the ring and flying it home.</summary>
public static class ShuttleTrip
{
    /// <summary>
    /// The board control: the suit boards the parked shuttle from within its reach, and the player leaves it on its
    /// pad. Out in the ring the player stays aboard, because the suit's work is in the bay.
    /// </summary>
    /// <param name="state">Where the shuttle is now.</param>
    /// <param name="distance">How far the suit is from the shuttle's middle, in metres.</param>
    /// <param name="shuttle">The shuttle's reach.</param>
    public static ShuttleStep Board(ShuttleState state, float distance, ShuttleTunables shuttle) => state switch
    {
        ShuttleState.Parked when distance <= shuttle.BoardReach => new(ShuttleState.Boarded, "Aboard the shuttle"),
        ShuttleState.Parked => new(
            state,
            Wording.Invariant($"The shuttle is {distance:0} m away. Board it from within {shuttle.BoardReach:0} m")),
        ShuttleState.Boarded => new(ShuttleState.Parked, "Left the shuttle"),
        _ => new(state, "Fly home to the bay before you leave the shuttle"),
    };

    /// <summary>The launch control: a boarded shuttle launches into the ring, and from there flies home.</summary>
    public static ShuttleStep Launch(ShuttleState state) => state switch
    {
        ShuttleState.Boarded => new(ShuttleState.Flying, "Launched into the middle band of the ring"),
        ShuttleState.Flying => new(ShuttleState.Boarded, "Back on the pad in the bay"),
        _ => new(state, "Board the shuttle before you launch it"),
    };

    /// <summary>Where the shuttle is, in words for the cockpit.</summary>
    public static string Where(ShuttleState state) =>
        state == ShuttleState.Flying ? "Shuttle, in the middle band of the ring" : "Shuttle, on its pad in the bay";
}
