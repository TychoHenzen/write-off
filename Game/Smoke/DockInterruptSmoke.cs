using System.Linq;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of a docking cut short: the jaws are let go, the wreck is released and the beams are still
/// reaching out for it when the player docks the next hauler. The draw ends with its body gone, and the hauler the key
/// docked stays in the berth after the draw's whole time has passed, for the draw no longer docks its own over it.
/// </summary>
public partial class DockInterruptSmoke : Node
{
    private const int SettleFrames = 10;

    // The beams take 1.5 s to reach out, which is 90 frames, and the whole draw takes 5.5 s, which is 330 frames.
    private const int PartWayFrames = 60;
    private const int PastTheDrawFrames = 290;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await Hangar.Ring.BuildAsync();
        var wreck = Hangar.Ring.Bodies[0];
        DockStage.SetDown(Bay, Hangar, wreck);
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        await SmokeChecks.Tap(tree, UiActions.ClearBerth);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        await SmokeChecks.PhysicsFrames(tree, PartWayFrames);
        SmokeChecks.ExpectEqual(Draws(), 1, "the draws running while the beams reach out");
        await SmokeChecks.Tap(tree, UiActions.NextHauler);
        SmokeChecks.ExpectEqual(Draws(), 0, "the draws running once the next hauler is docked");
        var inBay = GodotObject.IsInstanceValid(wreck) && wreck.IsInsideTree();
        SmokeChecks.ExpectEqual(inBay, false, "whether the towed body is still in the bay");
        var docked = Bay.Ship.Graph;
        await SmokeChecks.PhysicsFrames(tree, PastTheDrawFrames);
        SmokeChecks.ExpectEqual(Bay.Ship.Graph, docked, "the ship in the jaws once the draw's time has passed");
        SmokeChecks.Pass(this);
    }

    private int Draws() => Bay.GetChildren().OfType<WreckDraw>().Count();
}
