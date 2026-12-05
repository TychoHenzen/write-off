using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Controls;
using WriteOff.Core.Eva;
using WriteOff.Core.Feedback;
using WriteOff.Core.Grappling;
using WriteOff.Core.Physics;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Feedback;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The breaking bay. As the main scene it is also the composition root: it loads the data files and wires up nodes.
/// </summary>
public partial class BreakingBay : Node3D
{
    private const string ControlsFile = "controls.json";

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

    /// <summary>A hand-built ship file to break instead of the generated hauler, as the smoke checks do.</summary>
    [Export]
    public string ShipFile { get; set; } = "";

    public override void _Ready()
    {
        var controls = LoadControls();
        var layout = DataFiles.Load<BayLayout>("bay.json");
        var structure = DataFiles.Load<StructureTunables>("structure.json");
        var sorting = DataFiles.Load<SortingRules>("sorting.json");
        var docked = DockedShip.Load(ShipFile, structure, sorting);

        AddChild(BayFence.Build(layout.Walls()));
        Crater.Build(DataFiles.Load<CraterLayout>("crater.json"), layout.Floor);
        Ship.Position = layout.ShipOrigin.ToGodot();
        Ship.Build(docked.Graph, new MaterialOverlay(sorting.Catalog));
        Beams.Build(DataFiles.Load<BeamTunables>("beams.json"), layout.BeamSiteFor(docked.Graph));
        Player.Position = layout.PlayerSpawn.ToGodot();
        Player.Configure(DataFiles.Load<EvaTunables>("eva.json"));
        var grapple = DataFiles.Load<GrappleTunables>("grapple.json");
        var tanks = new TankFarm();
        var hand = new ToolHand(DataFiles.Load<ToolTunables>("tools.json"), grapple, tanks);
        Player.Tools.Configure(hand, sorting.Grades, Ship);
        Drops.Build(sorting, tanks, Ship);
        Budget.Configure(new ActiveBodyBudget(DataFiles.Load<PhysicsTunables>("physics.json")));
        Hud.Watch(Player, controls);
        Hud.ShowShip(docked.Name);
        Feedback.Configure(DataFiles.Load<FeedbackTunables>("feedback.json"), this);
    }

    private static ControlBindings LoadControls()
    {
        var controls = DataFiles.Load<ControlBindings>(ControlsFile);
        controls.Require(EvaControls.Actions.Concat(ToolControls.Actions).Concat(UiActions.All), ControlsFile);
        InputBindings.Register(controls, ControlsFile);
        return controls;
    }
}
