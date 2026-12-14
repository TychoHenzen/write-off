using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Controls;
using WriteOff.Core.Eva;
using WriteOff.Core.Feedback;
using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Physics;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Feedback;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;
using WriteOff.Game.Preview;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The breaking bay. As the main scene it is also the composition root: it loads the data files, wires up nodes and
/// docks the ship, and docks the next hauler when asked.
/// </summary>
public partial class BreakingBay : Node3D
{
    private const string ControlsFile = "controls.json";

    private Berth _berth = null!;
    private Box _captureZone;

    [Export]
    public EvaPlayer Player { get; set; } = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public ShipView Ship { get; set; } = null!;

    [Export]
    public DropPoints Drops { get; set; } = null!;

    [Export]
    public TractorBeams Beams { get; set; } = null!;

    [Export]
    public PieceBudget Budget { get; set; } = null!;

    [Export]
    public FeedbackForm Feedback { get; set; } = null!;

    [Export]
    public Crater Crater { get; set; } = null!;

    [Export]
    public BatchPreview Batch { get; set; } = null!;

    /// <summary>A hand-built ship file to break instead of the generated hauler, as the smoke checks do.</summary>
    [Export]
    public string ShipFile { get; set; } = "";

    public override void _Ready()
    {
        var controls = LoadControls();
        var layout = DataFiles.Load<BayLayout>("bay.json");
        _captureZone = layout.CaptureZone;

        AddChild(BayFence.Build(layout.Walls()));
        Crater.Build(DataFiles.Load<CraterLayout>("crater.json"), layout.Floor);
        Ship.Position = layout.ShipOrigin.ToGodot();
        Player.Position = layout.PlayerSpawn.ToGodot();
        Player.Configure(DataFiles.Load<EvaTunables>("eva.json"));
        Budget.Configure(new ActiveBodyBudget(DataFiles.Load<PhysicsTunables>("physics.json")));
        Hud.Watch(Player, controls);
        var generator = DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile);
        _berth = new Berth(this, layout, new Shipyard(generator, Ship.Art));
        _berth.Dock(ShipFile);
        Batch.Configure(_berth);
        Feedback.Configure(DataFiles.Load<FeedbackTunables>("feedback.json"), this, new GitHubCli());
    }

    /// <summary>Docks the generated hauler of <paramref name="seed"/> in place of the ship in the bay.</summary>
    public void Dock(int seed) => _berth.DockSeed(seed);

    /// <summary>Whether the global <paramref name="point"/> is in the capture zone in front of the bay.</summary>
    public bool InCaptureZone(Vector3 point) => _captureZone.Contains(ToLocal(point).ToNumerics());

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.NextHauler))
        {
            _berth.DockNext();
        }
    }

    private static ControlBindings LoadControls()
    {
        var controls = DataFiles.Load<ControlBindings>(ControlsFile);
        controls.Require(EvaControls.Actions.Concat(ToolControls.Actions).Concat(UiActions.All), ControlsFile);
        InputBindings.Register(controls, ControlsFile);
        return controls;
    }
}
