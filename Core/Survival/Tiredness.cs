namespace WriteOff.Core.Survival;

/// <summary>How tired the player is: it builds with every second awake, and each wave is announced first.</summary>
public sealed class Tiredness(TirednessTunables tunables)
{
    private double _awakeSeconds;

    /// <summary>How tired the player is now.</summary>
    public TirednessLevel Level =>
        _awakeSeconds >= tunables.MildAfterSeconds ? TirednessLevel.Mild : TirednessLevel.Rested;

    /// <summary>Where the player is in a wave: nothing coming, a wave announced, or the wave itself.</summary>
    public TirednessPhase Phase
    {
        get
        {
            var cycle = tunables.MildClearSeconds + tunables.AnnounceSeconds + tunables.MildWaveSeconds;
            var intoCycle = (_awakeSeconds - tunables.MildAfterSeconds) % cycle;
            if (intoCycle < tunables.MildClearSeconds)
            {
                return TirednessPhase.Clear;
            }

            return intoCycle < tunables.MildClearSeconds + tunables.AnnounceSeconds
                ? TirednessPhase.Announced
                : TirednessPhase.Wave;
        }
    }

    /// <summary>How much of its normal response the player's controls keep: 1 normally, less during a wave.</summary>
    public double ControlResponse => Phase == TirednessPhase.Wave ? tunables.MildWaveResponse : 1;

    /// <summary>Lets the player stay awake for <paramref name="deltaSeconds"/> more seconds.</summary>
    public void Pass(double deltaSeconds) => _awakeSeconds += deltaSeconds;
}
