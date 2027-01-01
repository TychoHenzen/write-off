using System.Numerics;

namespace WriteOff.Core.Survival;

/// <summary>
/// How tired the player is: it builds with every second awake, faster while a tool is in use or a store of food or
/// water is gone, and only sleep clears it. Morale moves when each level starts. Each wave is announced first.
/// </summary>
public sealed class Tiredness(TirednessTunables tunables)
{
    private double _tiredSeconds;
    private double _waveSeconds;
    private bool _useKeyHeld;
    private bool _working;

    /// <summary>How tired the player is now.</summary>
    public TirednessLevel Level => Pace.LevelOf(_tiredSeconds);

    /// <summary>
    /// What the player's supplies and morale do to their tiredness: an empty food or water store builds it faster,
    /// and morale moves every level later, or sooner below 0. Whoever tracks the station's day keeps it up to date.
    /// </summary>
    public Wellbeing Wellbeing { get; set; }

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
    public double ControlResponse =>
        Dozing ? 0
        : Phase == TirednessPhase.Wave ? tunables.MildWaveResponse
        : 1;

    /// <summary>The tiredness as a save keeps it. Setting it goes on from there.</summary>
    public TirednessState State
    {
        get => new() { TiredSeconds = _tiredSeconds, WaveSeconds = _waveSeconds };
        set => (_tiredSeconds, _waveSeconds) = (value.TiredSeconds, value.WaveSeconds);
    }

    /// <summary>Whether the player has dozed off: a severe wave is on and their eyes are shut.</summary>
    public bool Dozing => Phase == TirednessPhase.Wave && Level == TirednessLevel.Severe;

    /// <summary>
    /// How far the player's hand has drifted off the crosshair, as yaw in x and pitch in y, in radians. A heavy wave
    /// takes the hand away from the mark and back by its end, and each wave drifts toward a different side.
    /// </summary>
    public Vector2 AimDrift => Level == TirednessLevel.Heavy ? Clock.Drift : Vector2.Zero;

    // A rested player has no wave on, even when morale put mild tiredness off in the middle of one.
    private WaveClock Clock => new(tunables, Level == TirednessLevel.Rested ? 0 : _waveSeconds);

    private TirednessPace Pace => new(tunables, Wellbeing);

    /// <summary>
    /// Takes the state of the use key, and returns whether the tool is in use. A player who dozes off
    /// cannot let go, so the tool stays as it was until the wave ends. A tool in use is hard work, which tires the
    /// player faster until the next <see cref="Pass"/>.
    /// </summary>
    public bool UseKey(UseKeyState key)
    {
        if (!Dozing || key == UseKeyState.Interrupted)
        {
            _useKeyHeld = key == UseKeyState.Held;
        }

        _working |= _useKeyHeld;
        return _useKeyHeld;
    }

    /// <summary>
    /// Lets the player stay awake for <paramref name="deltaSeconds"/> more seconds of play. The waves keep that pace
    /// from the moment mild tiredness starts, however hard the player has worked and however long the call.
    /// </summary>
    public void Pass(double deltaSeconds)
    {
        var rate = _working ? Pace.HardWorkRate : Pace.Rate;
        _tiredSeconds += deltaSeconds * rate;
        _waveSeconds += Math.Clamp((_tiredSeconds - Pace.MildAfterSeconds) / rate, 0, deltaSeconds);
        _working = false;
    }

    /// <summary>Lets the player sleep: they are rested, and no wave is coming.</summary>
    public void Rest()
    {
        _tiredSeconds = 0;
        _waveSeconds = 0;
        _working = false;
    }
}
