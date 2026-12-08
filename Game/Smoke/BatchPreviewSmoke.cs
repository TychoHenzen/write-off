using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the batch preview: with the Halvorsen hauler of seed 1 docked, the owner opens the preview and
/// clicks its second ship, and the preview closes on the bay with seed 2's Meridian hauler in the jaws.
/// </summary>
public partial class BatchPreviewSmoke : Node
{
    private const int SettleFrames = 60;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, "Halvorsen Yards, early, 55 m", "the first nameplate");

        await SmokeChecks.Tap(tree, UiActions.BatchPreview);
        await SmokeGui.Click(tree, Bay.Batch.Ships[1]);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);

        SmokeChecks.ExpectEqual(Bay.Batch.Visible, false, "whether the preview is still open");
        SmokeChecks.ExpectEqual(Bay.Hud.Nameplate.Text, "Meridian Kinetic, middle, 55 m", "the HUD's nameplate");
        SmokeChecks.Pass(this);
    }
}
