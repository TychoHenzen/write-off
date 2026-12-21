using System;
using System.Collections.Generic;
using System.IO;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Saves;

/// <summary>
/// Builds a fresh bay in place of the one being left, and puts a save into it. A fresh bay holds nothing of the game
/// left behind, so only what the save holds comes back. When the save cannot be put into it, as after a change to how
/// ships are built, the game being left comes back and says why.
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
        parent.AddChild(fresh);
        var opened = fresh.GetNode<SaveDesk>("SaveDesk");
        opened.Folder = desk.Folder;
        try
        {
            GameSaves.Apply(opened, game);
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException or KeyNotFoundException
            or InvalidDataException)
        {
            parent.RemoveChild(fresh);
            fresh.QueueFree();
            parent.AddChild(old);
            MakeCurrent(tree, old, current);
            desk.Say($"Could not load: {e.Message}");
            return;
        }

        old.QueueFree();
        MakeCurrent(tree, fresh, current);
        opened.Say($"Loaded day {game.Station.Day.Number}");
    }

    private static void MakeCurrent(SceneTree tree, Node bay, bool current)
    {
        if (current)
        {
            tree.CurrentScene = bay;
        }
    }
}
