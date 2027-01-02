using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of saving in the middle of a break. The player cuts five pieces off the docked wreck, puts two in
/// a bin, saves and quits. Loading the save into a fresh game brings back the same cuts, the three loose pieces where
/// they floated and the same pieces in the bin. The earlier save of the run, from before the cuts, still loads, and a
/// save taken after the jaws let go loads with them empty. A save the game cannot build leaves the game in place and
/// says why.
/// </summary>
public partial class SaveSmoke : Node
{
    private const int SettleFrames = 90;

    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"write-off-save-{Guid.NewGuid():N}");
    private SaveLoads _loads = null!;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        _loads = new SaveLoads(this, _folder, Bay);
        SaveLoads.Desk(Bay).Folder = _folder;
        var saved = await SaveMidBreak(tree);
        await ExpectLoaded(tree, saved);
        var older = await _loads.Pick(1);
        SmokeChecks.ExpectEqual(SaveRuns.Cuts(older), 0, "the parts changed in the save from before the cuts");
        SmokeChecks.ExpectEqual(older.Stores.Today.Number, 2, "the day of the save from before the cuts");
        await ExpectEmptyJawsLoad(tree);
        await _loads.ExpectBrokenSaveRefused();
        Directory.Delete(_folder, true);
        SmokeChecks.Pass(this);
    }

    // Two saves: one of the wreck as it docked, on day 2 with the ring flown out to, and one mid-break.
    private async Task<BayTold> SaveMidBreak(SceneTree tree)
    {
        await StationChecks.EndDays(tree, 1);
        await SaveRuns.FlyOutAndBack(Bay, SaveLoads.Desk(Bay));
        Bay.Story.Log.Reads(["pods-away"]);
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        await SmokeChecks.PhysicsFrames(tree, 2);
        SaveRuns.CutAndBin(Bay);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SaveRuns.FloatByTheWreck(Bay);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        var saved = BayTold.Of(Bay);
        SmokeChecks.ExpectEqual(saved.Loose.Length, 3, "the loose pieces at the save");
        SmokeChecks.ExpectEqual(saved.Binned.Length, 2, "the pieces in the bin at the save");
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        SmokeChecks.ExpectEqual(new SaveFolder(_folder).List().Count, 2, "the saves kept, the earlier one too");
        return saved;
    }

    // Loaded into a fresh game, the cuts and pieces are the saved ones at once and after the bins have settled.
    private async Task ExpectLoaded(SceneTree tree, BayTold saved)
    {
        var expectedRing = RingSaves.Of(SaveLoads.Desk(Bay).Ring);
        var expectedChanges = SaveJson.Write(BaySaves.Of(Bay).Changes);
        var loaded = await _loads.InAFreshGame();
        loaded.Story.OpenMap();
        SmokeChecks.ExpectEqual(loaded.Story.Map.Marks.Any(mark => mark.Id == "place:beacon"), true,
            "the known beacon clue after save and reload");
        SmokeChecks.ExpectEqual(loaded.Story.Map.Marks.Any(mark => mark.Id == "place:tally"), false,
            "the undiscovered tally stays hidden after save and reload");
        loaded.Story.OpenMap();
        SmokeChecks.ExpectEqual(SaveJson.Write(BaySaves.Of(loaded).Changes), expectedChanges,
            "the original docking remains the base of the re-saved cut record");
        var loadedRing = RingSaves.Of(SaveLoads.Desk(loaded).Ring);
        SmokeChecks.ExpectEqual(loadedRing?.Wrecks.Count, expectedRing?.Wrecks.Count, "the ring wrecks after loading");
        SmokeChecks.ExpectEqual(RingSeeds(loadedRing), RingSeeds(expectedRing), "the ring wreck seeds after loading");
        saved.ExpectSameAs(BayTold.Of(loaded), 0.05f);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        saved.ExpectSameAs(BayTold.Of(loaded), 0.5f);
        SmokeChecks.ExpectEqual(SaveRuns.Signs(loaded), saved.Signs, "the signs of the bins after loading");
    }

    private static string RingSeeds(SavedRing? ring) =>
        ring is null ? string.Empty : string.Join(",", ring.Wrecks.Select(wreck => wreck.Seed));

    // With the jaws let go, what is in the bins is all that is left of the wreck.
    private async Task ExpectEmptyJawsLoad(SceneTree tree)
    {
        SaveRuns.CutAndBin(_loads.Bay);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        await SmokeChecks.Tap(tree, UiActions.ClearBerth);
        var let = BayTold.Of(_loads.Bay);
        await SmokeChecks.Tap(tree, UiActions.SaveGame);
        var loaded = await _loads.Pick(0);
        let.ExpectSameAs(BayTold.Of(loaded), 0.5f);
        DockChecks.ExpectEmptyJaws(loaded);
    }
}
