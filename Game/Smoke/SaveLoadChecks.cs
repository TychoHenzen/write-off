using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

internal static class SaveLoadChecks
{
    private const int SettleFrames = 90;

    internal static async Task ExpectLoaded(SceneTree tree, SaveLoads loads, BayTold saved)
    {
        var expectedRing = RingSaves.Of(SaveLoads.Desk(loads.Bay).Ring);
        var expectedChanges = SaveJson.Write(BaySaves.Of(loads.Bay).Changes);
        var loaded = await loads.InAFreshGame();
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
}
