using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of saving in the middle of a break. The player cuts five pieces off the docked wreck, puts two in
/// bins, saves and quits. Loading the save into a fresh game brings back the same cuts, the three loose pieces where
/// they floated and the same pieces in the bins. The earlier save of the run, from before the cuts, still loads.
/// </summary>
public partial class SaveSmoke : Node
{
    private const int SettleFrames = 90;

    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"write-off-save-{Guid.NewGuid():N}");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        Desk(Bay).Folder = _folder;
        // A day passes and the shuttle flies out, so the save has a day and a ring to bring back.
        await StationChecks.EndDays(tree, 1);
        await SaveRuns.FlyOutAndBack(Bay, Desk(Bay));
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SaveRuns.CutAndBin(Bay);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var saved = BayTold.Of(Bay);
        SmokeChecks.ExpectEqual(saved.Loose.Length, 3, "the loose pieces at the save");
        SmokeChecks.ExpectEqual(saved.Binned.Length, 2, "the pieces in the bins at the save");
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        SmokeChecks.ExpectEqual(new SaveFolder(_folder).List().Count, 2, "the saves kept, the earlier one too");

        await ExpectLoaded(tree, saved);
        var older = await Load(tree, 1);
        SmokeChecks.ExpectEqual(SaveRuns.Cuts(older), 0, "the parts changed in the save from before the cuts");
        SmokeChecks.ExpectEqual(older.Stores.Today.Number, 2, "the day of the save from before the cuts");
        Directory.Delete(_folder, true);
        SmokeChecks.Pass(this);
    }

    // Loaded into a fresh game, the cuts and pieces are the saved ones at once and after the bins have settled.
    private async Task ExpectLoaded(SceneTree tree, BayTold saved)
    {
        var loaded = await LoadInAFreshGame(tree);
        saved.ExpectSameAs(BayTold.Of(loaded), 0.05f);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        saved.ExpectSameAs(BayTold.Of(loaded), 0.5f);
        SmokeChecks.ExpectEqual(SaveRuns.Signs(loaded), saved.Signs, "the signs of the bins after loading");
    }

    private static SaveDesk Desk(BreakingBay bay) => bay.GetNode<SaveDesk>("SaveDesk");

    // Quitting leaves nothing but the files: the bay goes, and a new game starts in a fresh one.
    private async Task<BreakingBay> LoadInAFreshGame(SceneTree tree)
    {
        var scene = GD.Load<PackedScene>(Bay.SceneFilePath);
        RemoveChild(Bay);
        Bay.QueueFree();
        Bay = scene.Instantiate<BreakingBay>();
        AddChild(Bay);
        await SmokeChecks.PhysicsFrames(tree, 2);
        Desk(Bay).Folder = _folder;
        SmokeChecks.ExpectEqual(SaveRuns.Cuts(Bay), 0, "the parts changed in a new game");
        return await Load(tree, 0);
    }

    // The load key lists the saves, newest first, and the keyboard picks one.
    private async Task<BreakingBay> Load(SceneTree tree, int down)
    {
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        var list = Desk(Bay).List;
        SmokeChecks.ExpectEqual(list.IsOpen, true, "whether the list of saves is open");
        SmokeChecks.ExpectEqual(list.Entries.ItemCount, 2, "the saves on the list");
        for (var press = 0; press < down; press++)
        {
            await SmokeChecks.Tap(tree, "ui_down");
        }

        var old = Bay;
        await SmokeChecks.Tap(tree, "ui_accept");
        await SmokeChecks.PhysicsFrames(tree, 2);
        Bay = GetChildren().OfType<BreakingBay>().Single();
        SmokeChecks.ExpectEqual(Bay != old, true, "whether the save loaded into a fresh bay");
        SmokeChecks.ExpectEqual(tree.Paused, false, "whether the game is still paused after loading");
        return Bay;
    }
}
