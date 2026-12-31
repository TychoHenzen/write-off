using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>Keeps the active bay and loads saves from a temporary folder.</summary>
public sealed class SaveLoads(Node root, string folder, BreakingBay first)
{
    public BreakingBay Bay { get; private set; } = first;

    public static SaveDesk Desk(BreakingBay bay) => bay.GetNode<SaveDesk>("SaveDesk");

    // Quitting leaves nothing but the files: the bay goes, and a new game starts in a fresh one.
    public async Task<BreakingBay> InAFreshGame()
    {
        var tree = root.GetTree();
        var scene = GD.Load<PackedScene>(Bay.SceneFilePath);
        root.RemoveChild(Bay);
        Bay.QueueFree();
        Bay = scene.Instantiate<BreakingBay>();
        root.AddChild(Bay);
        await SmokeChecks.PhysicsFrames(tree, 2);
        Desk(Bay).Folder = folder;
        SmokeChecks.ExpectEqual(SaveRuns.Cuts(Bay), 0, "the parts changed in a new game");
        return await Pick(0);
    }

    // A save whose wreck has a joint to a part the generator does not make, as an older one may after it changes.
    /// <summary>Loads such a save, which must leave the game in place and say why.</summary>
    public async Task ExpectBrokenSaveRefused()
    {
        var tree = root.GetTree();
        var saves = new SaveFolder(folder);
        var game = SaveFolder.Read(saves.List()[0]);
        var joint = Bay.Ship.Graph.Joints[0];
        var broken = joint with { Id = new JointId(int.MaxValue), A = new PartId("no-such-part") };
        var changes = game.Bay.Changes with { Joints = [.. game.Bay.Changes.Joints, broken] };
        saves.Write(game with { SavedAt = DateTime.Now, Bay = game.Bay with { Changes = changes } });
        var before = Bay;
        var kept = BayTold.Of(before);
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        await SmokeChecks.Tap(tree, "ui_accept");
        await SmokeChecks.PhysicsFrames(tree, 2);
        var bays = root.GetChildren().OfType<BreakingBay>().ToList();
        SmokeChecks.ExpectEqual(bays.Count == 1 && bays[0] == before, true, "whether the game stayed after a bad load");
        kept.ExpectSameAs(BayTold.Of(before), 0.05f);
        var notice = before.Hud.Rescue.Text;
        var told = notice.StartsWith("Could not load: ", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(told, true, $"whether the failed load is told of in '{notice}'");
    }

    /// <summary>Loads the save below the newest through the on-screen list.</summary>
    public async Task<BreakingBay> Pick(int down)
    {
        var tree = root.GetTree();
        var saves = new SaveFolder(folder).List();
        var expectedRing = SaveFolder.Read(saves[down]).Ring;
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        var list = Desk(Bay).List;
        SmokeChecks.ExpectEqual(list.IsOpen, true, "whether the list of saves is open");
        SmokeChecks.ExpectEqual(list.Entries.ItemCount, saves.Count, "the saves on the list");
        for (var press = 0; press < down; press++)
        {
            await SmokeChecks.Tap(tree, "ui_down");
        }

        var old = Bay;
        await SmokeChecks.Tap(tree, "ui_accept");
        await SmokeChecks.PhysicsFrames(tree, 2);
        Bay = root.GetChildren().OfType<BreakingBay>().Single();
        await WaitForRing(tree, expectedRing);

        SmokeChecks.ExpectEqual(Bay != old, true, "whether the save loaded into a fresh bay");
        SmokeChecks.ExpectEqual(tree.Paused, false, "whether the game is still paused after loading");
        return Bay;
    }

    private async Task WaitForRing(SceneTree tree, SavedRing? expected)
    {
        if (expected is null)
        {
            return;
        }

        while (!RingMatches(Bay.GetNode<RingField>("Ring"), expected))
        {
            await SmokeChecks.PhysicsFrames(tree, 1);
        }

        await SmokeChecks.PhysicsFrames(tree, 2);
    }

    private static bool RingMatches(RingField ring, SavedRing saved) =>
        ring.IsBuilt
        && ring.Bodies.Count == saved.Wrecks.Count
        && ring.Bodies.Zip(saved.Wrecks).All(pair =>
            pair.First.Seed == pair.Second.Seed
            && pair.First.Damage.CrushedParts.SequenceEqual(pair.Second.Crushed));
}
