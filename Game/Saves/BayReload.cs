using Godot;
using WriteOff.Core.Saves;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Saves;

/// <summary>
/// Builds a fresh bay in place of the one being left, and puts a save into it. A fresh bay holds nothing of the game
/// left behind, so only what the save holds comes back.
/// </summary>
public static class BayReload
{
    public static void Replace(SaveDesk desk, SavedGame game)
    {
        var old = desk.Bay;
        var tree = old.GetTree();
        var parent = old.GetParent();
        var current = tree.CurrentScene == old;
        var fresh = GD.Load<PackedScene>(old.SceneFilePath).Instantiate<BreakingBay>();
        fresh.Name = old.Name;
        fresh.ShipFile = old.ShipFile;
        parent.RemoveChild(old);
        old.QueueFree();
        parent.AddChild(fresh);
        if (current)
        {
            tree.CurrentScene = fresh;
        }

        var opened = fresh.GetNode<SaveDesk>("SaveDesk");
        opened.Folder = desk.Folder;
        GameSaves.Apply(opened, game);
        opened.Say($"Loaded day {game.Station.Day.Number}");
    }
}
