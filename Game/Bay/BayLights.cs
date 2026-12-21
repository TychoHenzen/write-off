using Godot;
using WriteOff.Core.Power;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the bay's lights show for where the station is in its orbit. The sun lights the bay in the sunlit arc. In the
/// planet's shadow the sun is gone and the floodlights light the bay alone. With the power run out nothing of the
/// station shines, and only the suit's lamp and the ring-shine are left.
/// </summary>
public partial class BayLights : Node
{
    // While the bay is dark, a ship docked or a part stripped since it went dark has to be put out too.
    private const int RecheckFrames = 30;

    private readonly Blackout _blackout = new();
    private readonly BeamsOut _beams = new();
    private ShadowPhase? _shown;
    private int _sinceCheck;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public DirectionalLight3D Sun { get; set; } = null!;

    [Export]
    public Floodlights Floodlights { get; set; } = null!;

    [Export]
    public ShadowSky Sky { get; set; } = null!;

    /// <summary>The parked shuttle's lamp.</summary>
    [Export]
    public Light3D ShuttleLamp { get; set; } = null!;

    [Export]
    public Camera3D ShuttleView { get; set; } = null!;

    /// <summary>The approach corridor's guide lights and capture zone.</summary>
    [Export]
    public Node3D Guide { get; set; } = null!;

    [Export]
    public Workshop Workshop { get; set; } = null!;

    public void Show(ShadowPhase phase)
    {
        // The shuttle's own lamp and the guide lights are its instruments, so they stay on for whoever flies it.
        var stationDark = phase == ShadowPhase.Dark && !ShuttleView.Current;
        ShuttleLamp.Visible = !stationDark;
        Guide.Visible = !stationDark;
        if (_shown != phase)
        {
            Switch(phase);
        }

        if (phase == ShadowPhase.Dark && ++_sinceCheck >= RecheckFrames)
        {
            PutOut();
        }
    }

    public override void _ExitTree() => Relight();

    private void Switch(ShadowPhase phase)
    {
        _shown = phase;
        Sun.Visible = phase == ShadowPhase.Sunlit;
        Sky.Show(phase);
        Floodlights.Show(phase);
        // The chamber's fill light would even out the floodlights' pools, so only the sun's phase has it.
        Bay.Crater.ChamberLight.Visible = phase == ShadowPhase.Sunlit;
        if (phase != ShadowPhase.Dark)
        {
            Relight();
            return;
        }

        PutOut();
    }

    private void Relight()
    {
        _blackout.Relight();
        _beams.Relight();
    }

    private void PutOut()
    {
        _sinceCheck = 0;
        _blackout.PutOut([Bay.Ship, Bay.Drops, Bay.Beams, Floodlights, Workshop]);
        _beams.PutOut(Bay.Beams);
    }
}
