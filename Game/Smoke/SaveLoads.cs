using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The bays the check of saving plays in, under its node <paramref name="root"/>, with the saves in
/// <paramref name="folder"/>. Loading replaces the bay, so this keeps hold of the newest one.
/// </summary>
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

    /// <summary>
    /// Loads the save <paramref name="down"/> places below the newest: the load key lists them, and the keyboard picks.
    /// </summary>
    public async Task<BreakingBay> Pick(int down)
    {
        var tree = root.GetTree();
        await SmokeChecks.Tap(tree, UiActions.LoadGame);
        var list = Desk(Bay).List;
        SmokeChecks.ExpectEqual(list.IsOpen, true, "whether the list of saves is open");
        SmokeChecks.ExpectEqual(list.Entries.ItemCount, new SaveFolder(folder).List().Count, "the saves on the list");
        for (var press = 0; press < down; press++)
        {
            await SmokeChecks.Tap(tree, "ui_down");
        }

        var old = Bay;
        await SmokeChecks.Tap(tree, "ui_accept");
        await SmokeChecks.PhysicsFrames(tree, 2);
        Bay = root.GetChildren().OfType<BreakingBay>().Single();
        SmokeChecks.ExpectEqual(Bay != old, true, "whether the save loaded into a fresh bay");
        SmokeChecks.ExpectEqual(tree.Paused, false, "whether the game is still paused after loading");
        return Bay;
    }
}
