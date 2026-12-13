using WriteOff.Core.Readouts;

namespace WriteOff.Core.Shuttle;

/// <summary>What the cockpit reads of the wreck in tow.</summary>
public static class TowReading
{
    /// <summary>The tow readout: the wreck's spin, what it is worth and how much of it is crushed.</summary>
    /// <param name="spin">How fast the wreck tumbles, in rad/s.</param>
    /// <param name="damage">What collisions have done to the wreck.</param>
    public static IReadOnlyList<string> Lines(float spin, WreckDamage damage) =>
    [
        "TRACTOR BEAM LOCKED",
        Wording.Invariant($"Spin {spin:0.00} rad/s"),
        Wording.Invariant($"Value {damage.Value:N0} cr, lost {damage.Lost:N0} cr"),
        Wording.Invariant($"Crushed {damage.Crushed} of {Wording.Counted(damage.Parts, "part")}"),
    ];
}
