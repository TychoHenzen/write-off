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
            var sinceMild = _awakeSeconds - tunables.MildAfterSeconds;
            if (sinceMild < tunables.MildClearSeconds)
            {
                return TirednessPhase.Clear;
            }

            return sinceMild < tunables.MildClearSeconds + tunables.AnnounceSeconds
                ? TirednessPhase.Announced
                : TirednessPhase.Wave;
        }
    }

    /// <summary>Lets the player stay awake for <paramref name="deltaSeconds"/> more seconds.</summary>
    public void Pass(double deltaSeconds) => _awakeSeconds += deltaSeconds;
}
