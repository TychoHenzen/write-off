using System;
using Godot;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>Flying back immediately must not save a partial ring or replace a bay whose generation is still active.</summary>
public partial class RingBuildGuardSmoke : Node
{
    [Export]
    public SaveDesk Desk { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        Desk.Folder = ProjectSettings.GlobalizePath($"user://ring-build-guard-{Guid.NewGuid():N}");
        var folder = new SaveFolder(Desk.Folder);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        SmokeChecks.ExpectEqual(Desk.Ring.IsBuilding, true, "the ring generates asynchronously after launch");
        await SmokeChecks.Tap(tree, UiActions.LaunchShuttle);
        await SmokeChecks.Tap(tree, UiActions.BoardShuttle);
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        SmokeChecks.ExpectEqual(Desk.Ring.IsBuilding, true, "the genuine early save occurs before ring completion");
        SmokeChecks.ExpectEqual(folder.List().Count, 0, "no partial ring save is written");
        SmokeChecks.ExpectEqual(Desk.Bay.GetNode<Label>("Hud/RescueNotice").Text.Contains("Wait for the ring"), true, "the player is told why saving waits");
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        SmokeChecks.ExpectEqual(Desk.List.IsOpen, false, "load cannot replace an actively generated ring");
        await Desk.Ring.BuildAsync();
        RingReadoutChecks.ExpectReady(Desk.Ring);
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        var slots = folder.List();
        SmokeChecks.ExpectEqual(slots.Count, 1, "normal saving resumes after ring completion");
        SmokeChecks.ExpectEqual(SaveFolder.Read(slots[0]).Ring?.Wrecks.Count ?? 0, 10, "the written save contains the completed ring");
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        SmokeChecks.ExpectEqual(Desk.List.IsOpen, true, "normal load menu resumes after ring completion");
        SmokeChecks.Pass(this);
    }
}
