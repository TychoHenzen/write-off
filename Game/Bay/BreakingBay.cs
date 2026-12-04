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
using WriteOff.Core.Tuning;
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
    private const string HaulerFile = "hauler.json";

    [Export]
    public EvaPlayer Player { get; set; } = null!;

    [Export]
    public HudLayer Hud { get; set; } = null!;

    [Export]
    public ShipView Ship { get; set; } = null!;

    [Export]
    public DropPoints Drops { get; set; } = null!;

    [Export]
    public PieceBudget Budget { get; set; } = null!;

    [Export]
    public FeedbackForm Feedback { get; set; } = null!;

    [Export]
    public Crater Crater { get; set; } = null!;

    [Export]
    public Material JawsMaterial { get; set; } = null!;

    public override void _Ready()
    {
        var controls = LoadControls();
        var layout = DataFiles.Load<BayLayout>("bay.json");
        var structure = DataFiles.Load<StructureTunables>("structure.json");
        var sorting = DataFiles.Load<SortingRules>("sorting.json");
        var hauler = LoadShip(HaulerFile, structure, sorting);
        var keel = hauler.Part(hauler.Keel).Shape.Bounds();

        AddChild(BayFence.Build(layout.Walls()));
        Crater.Build(DataFiles.Load<CraterLayout>("crater.json"), layout.Floor);
        AddChild(BayShell.Build("Jaws", layout.JawsAround(keel), JawsMaterial));
        Ship.Position = layout.ShipOrigin.ToGodot();
        Ship.Build(hauler, new MaterialOverlay(sorting.Catalog));
        Player.Position = layout.PlayerSpawn.ToGodot();
        Player.Configure(DataFiles.Load<EvaTunables>("eva.json"));
        var grapple = DataFiles.Load<GrappleTunables>("grapple.json");
        var tanks = new TankFarm();
        var hand = new ToolHand(DataFiles.Load<ToolTunables>("tools.json"), grapple, tanks);
        Player.Tools.Configure(hand, sorting.Grades, Ship);
        Drops.Build(sorting, tanks, Ship);
        Budget.Configure(new ActiveBodyBudget(DataFiles.Load<PhysicsTunables>("physics.json")));
        Hud.Watch(Player, controls);
        Feedback.Configure(DataFiles.Load<FeedbackTunables>("feedback.json"), this);
    }

    // A ship file may only use the materials the sorting file lists, since each needs a bin.
    private static StructureGraph LoadShip(string file, StructureTunables structure, SortingRules sorting)
    {
        var ship = DataFiles.Load<ShipDefinition>(file);
        TuningJson.ThrowIfAny(sorting.Unlisted(ship), file);
        return ShipAssembly.Assemble(ship, structure, file);
    }

    private static ControlBindings LoadControls()
    {
        var controls = DataFiles.Load<ControlBindings>(ControlsFile);
        controls.Require(EvaControls.Actions.Concat(ToolControls.Actions).Concat(UiActions.All), ControlsFile);
        InputBindings.Register(controls, ControlsFile);
        return controls;
    }
}
