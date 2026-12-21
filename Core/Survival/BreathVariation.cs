namespace WriteOff.Core.Survival;

/// <summary>
/// How much faster or slower than usual each breath goes, so that no breath repeats the one before it. The range is
/// cut into bands, and every round of breaths visits each band once in a new order, so any ten breaths in a row hold
/// a clearly short one and a clearly long one.
/// </summary>
public sealed class BreathVariation
{
    private const int Bands = 5;

    private readonly double _slowest;
    private readonly double _bandWidth;
    private readonly Random _random;
    private readonly int[] _order = Enumerable.Range(0, Bands).ToArray();
    private int _next = Bands;

    /// <summary>Breaths whose pitch and length stay within <paramref name="most"/> of the usual, as a share.</summary>
    public BreathVariation(double most, int seed)
    {
        _slowest = 1 / (1 + most);
        _bandWidth = (1 + most - _slowest) / Bands;
        _random = new Random(seed);
    }

    /// <summary>The next breath's speed, where 1 is the usual one. A faster breath is shorter and higher.</summary>
    public double NextSpeed()
    {
        if (_next == Bands)
        {
            StartRound();
        }

        return _slowest + ((_order[_next++] + _random.NextDouble()) * _bandWidth);
    }

    // A round never opens in the band that closed the last one, so two neighbouring breaths always differ.
    private void StartRound()
    {
        var last = _order[^1];
        _random.Shuffle(_order);
        if (_order[0] == last)
        {
            (_order[0], _order[^1]) = (_order[^1], _order[0]);
        }

        _next = 0;
    }
}
