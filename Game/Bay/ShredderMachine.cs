using System.Linq;
using Godot;
using WriteOff.Core.Readouts;
using WriteOff.Core.Sorting;
using WriteOff.Core.Station;
using WriteOff.Core.Survival;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>
/// The shredder in the bay, which stands beside the mixed chute once the station has built it. Its wide hopper is the
/// drop point the scrap is tipped into. Pressing use on the machine switches it on or off for the night, and its lamp
/// and panel say which.
/// </summary>
public partial class ShredderMachine : Node3D
{
    private uint _layer;
    private string _said = string.Empty;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    /// <summary>The machine's solid body, which the player presses use on and which the scrap rests on.</summary>
    [Export]
    public CollisionObject3D Body { get; set; } = null!;

    [Export]
    public MeshInstance3D Lamp { get; set; } = null!;

    /// <summary>The panel on the machine that says whether it is switched on and what a night costs.</summary>
    [Export]
    public Label3D Status { get; set; } = null!;

    [Export]
    public Material LampOn { get; set; } = null!;

    [Export]
    public Material LampOff { get; set; } = null!;

    public override void _Ready()
    {
        var points = DataFiles.Load<SortingRules>("sorting.json").DropPoints;
        var point = points.First(each => each.Kind == DropKind.Shredder);
        Position = point.Center.ToGodot();
        _layer = Body.CollisionLayer;
    }

    public override void _PhysicsProcess(double delta)
    {
        var today = Bay.Stores.Today;
        var built = today.Modules.Contains(ShredderTunables.Id);
        Visible = built;
        Body.CollisionLayer = built ? _layer : 0;
        HopperGate.Apply(Bay.Drops, today);
        if (!built)
        {
            return;
        }

        Show(today);
        if (CanSwitch())
        {
            Bay.Stores.Track(today with { ShredderOn = !today.ShredderOn });
        }
    }

    private bool CanSwitch() => InputOwnership.CanUse(ToolControls.UseTool)
        && Input.IsActionJustPressed(ToolControls.UseTool) && Aimed();

    private void Show(StationDay today)
    {
        Lamp.MaterialOverride = today.ShredderOn ? LampOn : LampOff;
        var power = Wording.Invariant($"{Bay.Stores.Catalogue.Shredder.PowerKwh:0.##}");
        var on = $"Switched on\nUses {power} kWh tonight";
        var state = today.ShredderOn ? on : "Switched off\nScrap waits in the hopper";
        var text = $"Shredder\n{state}\n[{BayControls.Keys(ToolControls.UseTool)}] to switch";
        if (text != _said)
        {
            Status.Text = _said = text;
        }
    }

    // Whether the crosshair rests on the machine within the tool's reach.
    private bool Aimed()
    {
        var player = Bay.Player;
        if (!player.Tools.Camera.Current || player.Tired.ControlResponse <= 0)
        {
            return false;
        }

        var hit = ToolAim.Cast(player.Tired.Aim(player.Tools.Camera), player.Tools.Hand.Reach, player.GetRid());
        return hit.Count > 0 && hit["collider"].AsGodotObject() == Body;
    }
}
