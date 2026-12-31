using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of docking: the shuttle locks its beam on the ring's wreck, seed 2's hauler, at rest in the capture
/// zone in front of the bay. While the jaws hold the bay's first hauler they refuse the release. Once the player lets
/// the jaws go and the berth is empty, the release docks: the jaws' beams reach out, lock onto the very body that was
/// towed and draw it into the berth, where the hauler of its seed takes its place in the same pose, with the parts
/// that a hit crushed in tow still crushed, and the value they cost still lost. Then the player flies home, leaves the
/// shuttle and cuts the hull the jaws hold.
/// </summary>
public partial class DockSmoke : Node
{
    private const int SettleFrames = 10;

    // The ring's other wrecks, the ring file's big one and the story's, stay in the ring whatever the jaws take.
    private int _others;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;

    [Export]
    public ShuttleHud Cockpit { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var staleReport = await PlaceBank(tree);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await Hangar.Ring.BuildAsync();
        var wreck = Hangar.Ring.Bodies[0];
        _others = Hangar.Ring.Bodies.Count - 1;
        var crushed = DockCrushChecks.Hit(wreck);
        DockStage.SetDown(Bay, Hangar, wreck);
        await SmokeChecks.Tap(tree, UiActions.TowLock);
        SmokeChecks.ExpectAbove((float)Hangar.Craft.TowedMass, 0, "the mass in tow");
        await ExpectRefused(tree);
        await SmokeChecks.Tap(tree, UiActions.ClearBerth);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        DockChecks.ExpectEmptyJaws(Bay);
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        SmokeChecks.ExpectEqual(Cockpit.Notice.Text, "The jaws hold the wreck", "the notice once released");
        SmokeChecks.ExpectEqual(Hangar.Ring.Bodies.Count, _others, "the wrecks left in the ring once released");
        DockChecks.ExpectSeed2InTheJaws(Bay, await DockChecks.DrawnIn(tree, Bay, wreck));
        DockCrushChecks.ExpectCarried(Bay, Hangar.Ring.Art.Crushed, crushed);
        var observation = SmokeChecks.PhysicsFrames(tree, 600);
        await WorkshopSmokeChecks.UseStaleReport(tree, Bay, staleReport);
        await FlyHomeAndLeave(tree);
        await DockChecks.ExpectCutHeld(tree, Bay);
        await observation;
        SmokeChecks.Pass(this);
    }

    private async Task FlyHomeAndLeave(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        SmokeChecks.ExpectEqual(Hangar.State, ShuttleState.Parked, "where the shuttle is once the player leaves it");
    }

    private async Task<WorkshopReport> PlaceBank(SceneTree tree)
    {
        Bay.Berth.DockSeed(1234);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        await SmokeChecks.Tap(tree, "dev_bank_on_bench");
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var report = Bay.Drops.Reports.OfType<WorkshopReport>().Single();
        return report;
    }

    // Design decision 6: the bay holds its first hauler, so the jaws refuse a second wreck and the pilot keeps it.
    private async Task ExpectRefused(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.TowRelease);
        SmokeChecks.ExpectEqual(Cockpit.Notice.Text, "The jaws are full", "the notice of a release the jaws refuse");
        SmokeChecks.ExpectAbove((float)Hangar.Craft.TowedMass, 0, "the mass still in tow after the refusal");
        SmokeChecks.ExpectEqual(Hangar.Ring.Bodies.Count, _others + 1, "the wrecks in the ring after the refusal");
    }
}
