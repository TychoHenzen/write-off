using System.Linq;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Player;

namespace WriteOff.Game.Bay;

/// <summary>
/// The workshop bench. A battery bank lying in its drop point is installed by pressing use on the bench: the bank
/// stays at the station, where it lengthens the power through the shadow, and no credits change hands.
/// </summary>
public partial class Workshop : Node3D
{
    // How far below the middle of the drop point's box the bench top stands, in metres.
    private const float BenchDrop = 1.8f;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    /// <summary>The bench's solid body, which the player presses use on.</summary>
    [Export]
    public CollisionObject3D Bench { get; set; } = null!;

    /// <summary>One model for each installed bank the bench can show.</summary>
    [Export]
    public Node3D Installed { get; set; } = null!;

    public override void _Ready()
    {
        var point = DataFiles.Load<SortingRules>("sorting.json").DropPoints
            .First(each => each.Kind == DropKind.WorkshopBench);
        Position = point.Center.ToGodot() + (Vector3.Down * BenchDrop);
        AddChild(new RecordsKey { Bay = Bay, Bench = Bench });
    }

    public override void _PhysicsProcess(double delta)
    {
        ShowInstalled();
        if (Input.IsActionJustPressed(ToolControls.UseTool) && Aimed() is { } bank)
        {
            Install(bank);
        }
    }

    private void ShowInstalled()
    {
        var banks = Bay.Stores.Today.BatteryBanks;
        for (var index = 0; index < Installed.GetChildCount(); index++)
        {
            Installed.GetChild<Node3D>(index).Visible = index < banks;
        }
    }

    // The bank on the bench, when the player presses use on the bench, or on the bank with a tool that does not grip.
    private RigidBody3D? Aimed()
    {
        var report = Bay.Drops.Reports.OfType<WorkshopReport>().FirstOrDefault();
        if (report?.Ready is not { } piece || !CanPress())
        {
            return null;
        }

        var bank = (RigidBody3D)Bay.Ship.Bodies.Of(piece.Parts[0].Id);
        var player = Bay.Player;
        var camera = player.Tools.Camera;
        var hit = ToolAim.Cast(player.Tired.Aim(camera), player.Tools.Hand.Reach, player.GetRid());
        return Presses(hit, bank) ? bank : null;
    }

    private bool CanPress() => Bay.Player.Tools.Camera.Current && Bay.Player.Tired.ControlResponse > 0;

    private bool Presses(Godot.Collections.Dictionary hit, RigidBody3D bank)
    {
        if (hit.Count == 0)
        {
            return false;
        }

        var target = hit["collider"].AsGodotObject();
        var gripping = Bay.Player.Tools.Hand.Selection.Tool == ToolKind.Grapple;
        return target == Bench || (target == bank && !gripping);
    }

    private void Install(RigidBody3D bank)
    {
        Bay.Ship.Discard([bank]);
        Bay.Stores.Track(Bay.Stores.Today.WithBatteryBank());
        var line = Bay.Power.Station.Line(Bay.Stores.Today.BatteryBanks);
        Bay.Hud.ShowRescue($"Battery bank installed.\n{line}", Bay.Power.Station.NoticeSeconds);
    }
}
