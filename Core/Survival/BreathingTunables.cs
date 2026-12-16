using WriteOff.Core.Tuning;

namespace WriteOff.Core.Survival;

/// <summary>How the player breathes, read from <c>Data/breathing.json</c>.</summary>
public sealed record BreathingTunables : ITunables
{
    /// <summary>
    /// How long one breath takes while no wave is coming, in seconds.
    /// ASSUMPTION: the GDD gives no rate, so a rested breath takes 4 s.
    /// </summary>
    public required double RestedBreathSeconds { get; init; }

    /// <summary>
    /// How long one breath takes once a wave's announcement has slowed it, in seconds.
    /// ASSUMPTION: the GDD says "your breathing slows" (docs/GDD.md:358) and gives no rate, so a breath takes 6 s.
    /// </summary>
    public required double SlowBreathSeconds { get; init; }

    /// <summary>
    /// How far one breath's length and pitch may stray from the usual, as a share.
    /// ASSUMPTION: #187 asks for slight variations and gives no figure, so a breath strays up to 10%.
    /// </summary>
    public required double BreathVariation { get; init; }

    /// <summary>
    /// How long one breath takes, in seconds, when the view has softened by <paramref name="haze"/>, from 0 to 1: the
    /// breathing slows along with the softening view.
    /// </summary>
    public double BreathSeconds(double haze) =>
        RestedBreathSeconds + ((SlowBreathSeconds - RestedBreathSeconds) * haze);

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("rested_breath_seconds", RestedBreathSeconds)
            .Concat(TuningChecks.Positive("breath_variation", BreathVariation))
            .Concat(SlowNotSlower());

    private IEnumerable<string> SlowNotSlower()
    {
        if (!(SlowBreathSeconds > RestedBreathSeconds))
        {
            yield return "slow_breath_seconds must be above rested_breath_seconds";
        }
    }
}
