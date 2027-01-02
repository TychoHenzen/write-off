using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>Flying back immediately must not save a partial ring or replace its bay during generation.</summary>
public partial class RingBuildGuardSmoke : Node
{
    [Export]
    public SaveDesk Desk { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        Desk.Folder = ProjectSettings.GlobalizePath($"user://ring-build-guard-{Guid.NewGuid():N}");
        var folder = new SaveFolder(Desk.Folder);
        await ExpectEarly(tree, folder);
        await Desk.Ring.BuildAsync();
        await ExpectReady(tree, folder);
        SmokeChecks.Pass(this);
    }

    private async Task ExpectEarly(SceneTree tree, SaveFolder folder)
    {
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        SmokeChecks.ExpectEqual(Desk.Ring.IsBuilding, true, "the ring generates asynchronously after launch");
        var partial = await RingBuildAbortSmoke.WaitForPartial(tree, Desk.Ring);
        SmokeChecks.ExpectEqual(partial.ProcessMode, ProcessModeEnum.Disabled,
            "incomplete wreck is not physically active");
        SmokeChecks.ExpectEqual(Desk.Ring.Bodies.Contains(partial), false,
            "incomplete wreck is not a scanner or towing target");
        await WreckBuildProgress.ExpectSection(tree, Desk.Ring, partial);
        await CheckApproach();
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        SmokeChecks.ExpectEqual(Desk.Ring.IsBuilding, true, "the genuine early save occurs before ring completion");
        SmokeChecks.ExpectEqual(folder.List().Count, 0, "no partial ring save is written");
        var notice = Desk.Bay.GetNode<Label>("Hud/RescueNotice").Text;
        SmokeChecks.ExpectEqual(notice.Contains("Wait for the ring"), true, "the player is told why saving waits");
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        SmokeChecks.ExpectEqual(Desk.List.IsOpen, false, "load cannot replace an actively generated ring");
    }

    private async Task ExpectReady(SceneTree tree, SaveFolder folder)
    {
        RingReadoutChecks.ExpectReady(Desk.Ring);
        var approach = Desk.Ring.GlobalPosition + Vector3.Back * 1300;
        var inward = Vector3.Forward * 40;
        SmokeChecks.ExpectEqual(Desk.Ring.LimitApproach(approach, inward, 1.0 / 60), inward,
            "the ready ring removes the temporary approach limit");
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        var slots = folder.List();
        SmokeChecks.ExpectEqual(slots.Count, 1, "normal saving resumes after ring completion");
        SmokeChecks.ExpectEqual(SaveFolder.Read(slots[0]).Ring?.Wrecks.Count ?? 0, 10,
            "the written save contains the completed ring");
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        SmokeChecks.ExpectEqual(Desk.List.IsOpen, true, "normal load menu resumes after ring completion");
    }

    private async Task CheckApproach()
    {
        // Place the test craft just within the conservative boundary to exercise a slower machine's guard,
        // not to claim that this is a real flight route. The real profiling fixture uses ordinary thrust only.
        var craft = Desk.Hangar.Craft;
        var origin = Desk.Ring.GlobalPosition;
        var start = origin + Vector3.Back * 1300;
        craft.Place(start, origin, ShuttleState.Flying);
        await SmokeChecks.Hold(GetTree(), "thrust_forward", 6);
        SmokeChecks.ExpectBelow(craft.GlobalPosition.DistanceTo(start), 0.05f,
            "the incomplete ring blocks only inward travel");
        SmokeChecks.ExpectEqual(Desk.Hangar.Cockpit.Notice.Text.Contains("Ring is being prepared"),
            true, "the pilot sees the preparation notice");
        await SmokeChecks.Hold(GetTree(), "thrust_back", 6);
        SmokeChecks.ExpectAbove(craft.GlobalPosition.DistanceTo(origin), 1300,
            "the shuttle can still move away from the boundary");
    }
}
