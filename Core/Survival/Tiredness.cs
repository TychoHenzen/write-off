namespace WriteOff.Core.Survival;

/// <summary>How tired the player is: it builds with every second awake, and each wave is announced first.</summary>
public sealed class Tiredness(TirednessTunables tunables)
{
    private double _awakeSeconds;
    private bool _useKeyHeld;

    /// <summary>How tired the player is now.</summary>
    public TirednessLevel Level
    {
        get
        {
            if (_awakeSeconds >= tunables.SevereAfterSeconds)
            {
                return TirednessLevel.Severe;
            }

            return _awakeSeconds >= tunables.MildAfterSeconds ? TirednessLevel.Mild : TirednessLevel.Rested;
        }
    }

    /// <summary>Where the player is in a wave: nothing coming, a wave announced, or the wave itself.</summary>
    public TirednessPhase Phase
    {
        get
        {
            var announceEnds = tunables.MildClearSeconds + tunables.AnnounceSeconds;
            var cycle = announceEnds + tunables.MildWaveSeconds;
            var intoCycle = (_awakeSeconds - tunables.MildAfterSeconds) % cycle;
            if (intoCycle < tunables.MildClearSeconds)
            {
                return TirednessPhase.Clear;
            }

            return intoCycle < announceEnds ? TirednessPhase.Announced : TirednessPhase.Wave;
        }
    }

    /// <summary>
    /// How much of its normal response the player's controls keep: 1 normally, less during a wave, and none while
    /// the player dozes off.
    /// </summary>
    public double ControlResponse
    {
        get
        {
            if (Dozing)
            {
                return 0;
            }

            return Phase == TirednessPhase.Wave ? tunables.MildWaveResponse : 1;
        }
    }

    private bool Dozing => Phase == TirednessPhase.Wave && Level == TirednessLevel.Severe;

    /// <summary>
    /// Takes whether the player holds the use key, and returns whether the tool is in use. A player who dozes off
    /// cannot let go, so the tool stays as it was until the wave ends.
    /// </summary>
    public bool UseKey(bool pressed)
    {
        if (!Dozing)
        {
            _useKeyHeld = pressed;
        }

        return _useKeyHeld;
    }

    /// <summary>Lets the player stay awake for <paramref name="deltaSeconds"/> more seconds.</summary>
    public void Pass(double deltaSeconds) => _awakeSeconds += deltaSeconds;
}
