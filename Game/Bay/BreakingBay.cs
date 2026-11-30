using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Controls;
using WriteOff.Core.Eva;
using WriteOff.Game.Common;
using WriteOff.Game.Hud;
using WriteOff.Game.Player;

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
    public Material WallMaterial { get; set; } = null!;

    public override void _Ready()
    {
        var controls = DataFiles.Load<ControlBindings>(ControlsFile);
        controls.Require(EvaControls.Actions.Concat(UiActions.All), ControlsFile);
        InputBindings.Register(controls, ControlsFile);

        var layout = DataFiles.Load<BayLayout>("bay.json");
        AddChild(BayShell.Build(layout, WallMaterial));
        Player.Position = layout.PlayerSpawn.ToGodot();
        Player.Configure(DataFiles.Load<EvaTunables>("eva.json"));
        Hud.Watch(Player, controls);
    }
}
