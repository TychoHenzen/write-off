using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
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
    public static async Task Replace(SaveDesk desk, SavedGame game)
    {
        var old = desk.Bay;
        var tree = old.GetTree();
        var current = tree.CurrentScene == old;
        var rollback = new RollbackContext(desk, old, tree, current);
        var fresh = NewLike(old);
        Swap(old, fresh);
        // If the process exits during an asynchronous restore, the fresh scene owns the detached rollback bay's lifetime.
        fresh.TreeExiting += rollback.ReleaseDetached;
        fresh.ProcessMode = Node.ProcessModeEnum.Disabled;
        var opened = fresh.GetNode<SaveDesk>("SaveDesk");
        opened.Folder = desk.Folder;
        var failure = await Apply(opened, game);
        fresh.TreeExiting -= rollback.ReleaseDetached;
        if (failure is not null)
        {
            RestoreAfterFailure(rollback, fresh, failure);
            return;
        }

        fresh.ProcessMode = Node.ProcessModeEnum.Inherit;
        old.QueueFree();
        if (current)
        {
            tree.CurrentScene = fresh;
        }

        opened.Say($"Loaded day {game.Station.Day.Number}");
    }

    private static void RestoreAfterFailure(RollbackContext rollback, BreakingBay fresh, string failure)
    {
        Swap(fresh, rollback.Original);
        fresh.QueueFree();
        if (rollback.WasCurrentScene)
        {
            rollback.Tree.CurrentScene = rollback.Original;
        }

        rollback.Desk.Say($"Could not load: {failure}");
    }

    private sealed record RollbackContext(SaveDesk Desk, BreakingBay Original, SceneTree Tree, bool WasCurrentScene)
    {
        public void ReleaseDetached()
        {
            if (GodotObject.IsInstanceValid(Original) && !Original.IsInsideTree())
            {
                Original.Free();
            }
        }
    }

    private static BreakingBay NewLike(BreakingBay old)
    {
        var bay = GD.Load<PackedScene>(old.SceneFilePath).Instantiate<BreakingBay>();
        bay.Name = old.Name;
        bay.ShipFile = old.ShipFile;
        return bay;
    }

    private static void Swap(Node leaving, Node coming)
    {
        var parent = leaving.GetParent();
        parent.RemoveChild(leaving);
        parent.AddChild(coming);
    }

    // Why the save could not be put into the bay, or null when it was.
    private static async Task<string?> Apply(SaveDesk desk, SavedGame game)
    {
        try
        {
            await GameSaves.Apply(desk, game);
            return null;
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException or KeyNotFoundException
            or InvalidDataException)
        {
            return e.Message;
        }
    }
}
