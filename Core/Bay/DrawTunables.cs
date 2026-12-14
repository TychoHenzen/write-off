using WriteOff.Core.Tuning;

namespace WriteOff.Core.Bay;

/// <summary>
/// How the jaws take in a wreck released in the capture zone, part of <c>Data/beams.json</c>: the beams first reach
/// out from the emitters and lock on, then draw the whole wreck into the berth.
/// </summary>
public sealed record DrawTunables
{
    /// <summary>How long the beams take to reach out from the emitters and lock onto the wreck, in seconds.</summary>
    public required float ReachSeconds { get; init; }

    /// <summary>How long the locked beams then take to draw the wreck into the berth, in seconds.</summary>
    public required float PullSeconds { get; init; }

    /// <summary>
    /// Where the draw stands <paramref name="seconds"/> after the wreck was released. The wreck stays where it was
    /// while the beams reach, then the pull eases in and out so the wreck starts and stops gently.
    /// </summary>
    public DrawStep At(float seconds)
    {
        var reach = Math.Clamp(seconds / ReachSeconds, 0, 1);
        var pulled = Math.Clamp((seconds - ReachSeconds) / PullSeconds, 0, 1);
        return new DrawStep(reach, pulled * pulled * (3 - (2 * pulled)));
    }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.reach_seconds", ReachSeconds)
            .Concat(TuningChecks.Positive($"{name}.pull_seconds", PullSeconds));
}
