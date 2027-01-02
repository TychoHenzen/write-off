using System;
using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>Exits during a real save replacement with a detached rollback bay and an incomplete fresh ring.</summary>
public partial class RingReloadAbortSmoke : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var desk = SaveLoads.Desk(Bay);
        desk.Folder = ProjectSettings.GlobalizePath($"user://ring-reload-abort-{Guid.NewGuid():N}");
        await desk.Ring.BuildAsync();
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        SmokeChecks.ExpectEqual(new SaveFolder(desk.Folder).List().Count, 1, "the real save before replacement");
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        await SmokeChecks.Tap(tree, "ui_accept");
        await SmokeChecks.PhysicsFrames(tree, 2);
        var fresh = GetChildren().OfType<BreakingBay>().Single();
        SmokeChecks.ExpectEqual(fresh != Bay && !Bay.IsInsideTree(),
            true, "the detached original and fresh replacement");
        var ring = SaveLoads.Desk(fresh).Ring;
        var partial = await RingBuildAbortSmoke.WaitForPartial(tree, ring);
        SmokeChecks.ExpectEqual(ring.IsBuilt, false, "the fresh save is genuinely still being restored");
        SmokeChecks.ExpectEqual(fresh.ProcessMode, ProcessModeEnum.Disabled, "input stays disabled during restore");
        SmokeChecks.ExpectEqual(fresh.Hud.Rescue.Text, "Loading saved game…", "truthful loading feedback");
        SmokeChecks.ExpectEqual(fresh.Hud.Rescue.Visible, true, "loading feedback is actually visible");
        GD.Print($"RING RELOAD ABORT: detached rollback bay, partial seed={partial.Seed}, "
            + $"owned children={partial.GetChildCount()}");
        SmokeChecks.Pass(this);
    }
}
