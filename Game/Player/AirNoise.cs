namespace WriteOff.Game.Player;

/// <summary>
/// The sound of moving air for the placeholder sounds: seeded noise, smoothed so it rushes instead of hissing. Every
/// instance gives the same samples.
/// </summary>
internal sealed class AirNoise
{
    private const uint Multiplier = 1664525u;
    private const uint Increment = 1013904223u;
    private const double Range = 2;

    private uint _seed = 1u;
    private double _air;

    /// <summary>
    /// The next sample, from -1 to 1. A higher <paramref name="smoothing"/>, up to 1, follows the noise closer and so
    /// sounds brighter.
    /// </summary>
    public double Next(double smoothing)
    {
        _seed = unchecked((_seed * Multiplier) + Increment);
        _air += ((_seed / (double)uint.MaxValue * Range) - 1 - _air) * smoothing;
        return _air;
    }
}
