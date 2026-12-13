using System.Numerics;

namespace WriteOff.Core.Survival;

/// <summary>How tired the player is: it builds with every second awake, and each wave is announced first.</summary>
public sealed class Tiredness(TirednessTunables tunables)
{
    private static readonly double GoldenAngle = Math.PI * (3 - Math.Sqrt(5));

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

            if (_awakeSeconds >= tunables.HeavyAfterSeconds)
            {
                return TirednessLevel.Heavy;
            }

            return _awakeSeconds >= tunables.MildAfterSeconds ? TirednessLevel.Mild : TirednessLevel.Rested;
        }
    }

    /// <summary>Where the player is in a wave: nothing coming, a wave announced, or the wave itself.</summary>
    public TirednessPhase Phase => Clock.Phase;

    /// <summary>
    /// How far the view has softened, from 0 to 1: it builds across the announcement, stays at 1 through the wave and
    /// is 0 when no wave is coming.
    /// </summary>
    public double Haze => Phase == TirednessPhase.Wave ? 1 : Clock.Announced;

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

    /// <summary>Whether the player has dozed off: a severe wave is on and their eyes are shut.</summary>
    public bool Dozing => Phase == TirednessPhase.Wave && Level == TirednessLevel.Severe;

    /// <summary>
    /// How far the player's hand has drifted off the crosshair, as yaw in x and pitch in y, in radians. A heavy wave
    /// takes the hand away from the mark and back by its end, and each wave drifts toward a different side.
    /// </summary>
    public Vector2 AimDrift
    {
        get
        {
            if (Level != TirednessLevel.Heavy)
            {
                return Vector2.Zero;
            }

            var away = tunables.HeavyDriftRadians * Math.Sin(Math.PI * Clock.Waved);
            var side = Clock.WavesGone * GoldenAngle;
            return new Vector2((float)(away * Math.Cos(side)), (float)(away * Math.Sin(side)));
        }
    }

    private WaveClock Clock => new(tunables, _awakeSeconds);

    /// <summary>
    /// Takes the state of the use key, and returns whether the tool is in use. A player who dozes off
    /// cannot let go, so the tool stays as it was until the wave ends.
    /// </summary>
    public bool UseKey(UseKeyState key)
    {
        if (!Dozing)
        {
            _useKeyHeld = key == UseKeyState.Held;
        }

        return _useKeyHeld;
    }

    /// <summary>Lets the player stay awake for <paramref name="deltaSeconds"/> more seconds.</summary>
    public void Pass(double deltaSeconds) => _awakeSeconds += deltaSeconds;
}
