using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Controls;
using WriteOff.Core.Eva;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;
using WriteOff.Game.Ship;
using GradeScale = WriteOff.Core.Materials.GradeScale;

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
    public Material WallMaterial { get; set; } = null!;

    [Export]
    public Material JawsMaterial { get; set; } = null!;

    public override void _Ready()
    {
        var controls = LoadControls();
        var layout = DataFiles.Load<BayLayout>("bay.json");
        var structure = DataFiles.Load<StructureTunables>("structure.json");
        var hauler = ShipAssembly.Assemble(DataFiles.Load<ShipDefinition>(HaulerFile), structure, HaulerFile);
        var keel = hauler.Part(hauler.Keel).Shape.Bounds();

        AddChild(BayShell.Build("Walls", layout.Walls(), WallMaterial));
        AddChild(BayShell.Build("Jaws", layout.JawsAround(keel), JawsMaterial));
        Ship.Position = layout.ShipOrigin.ToGodot();
        Ship.Build(hauler);
        Player.Position = layout.PlayerSpawn.ToGodot();
        Player.Configure(DataFiles.Load<EvaTunables>("eva.json"));
        var grapple = DataFiles.Load<GrappleTunables>("grapple.json");
        var hand = new ToolHand(DataFiles.Load<ToolTunables>("tools.json"), grapple);
        Player.Tools.Configure(hand, DataFiles.Load<GradeScale>("grades.json"), Ship);
        Hud.Watch(Player, controls);
    }

    private static ControlBindings LoadControls()
    {
        var controls = DataFiles.Load<ControlBindings>(ControlsFile);
        controls.Require(EvaControls.Actions.Concat(ToolControls.Actions).Concat(UiActions.All), ControlsFile);
        InputBindings.Register(controls, ControlsFile);
        return controls;
    }
}
