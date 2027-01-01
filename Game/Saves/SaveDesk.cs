using System;
using System.IO;
using System.Linq;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;

namespace WriteOff.Game.Saves;

/// <summary>Handles save and load keys, preserving earlier saves and replacing the bay when a save is loaded.</summary>
public partial class SaveDesk : Node
{
    private double _noticeSeconds;

    [Export]
    public BreakingBay Bay { get; set; } = null!;
    [Export]
    public ShuttleHangar Hangar { get; set; } = null!;
    [Export]
    public RingField Ring { get; set; } = null!;
    [Export]
    public SaveList List { get; set; } = null!;

    /// <summary>The folder of the saves on disk. The smoke checks point it elsewhere.</summary>
    public string Folder { get; set; } = "";

    public override void _Ready()
    {
        var tunables = DataFiles.Load<SaveTunables>("saves.json");
        _noticeSeconds = tunables.NoticeSeconds;
        Folder = ProjectSettings.GlobalizePath(tunables.Folder);
        List.Picked += Load;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(UiActions.SaveGame))
        {
            Save();
        }

        if (@event.IsActionPressed(UiActions.LoadGame))
        {
            if (ReadyRing(false))
            {
                List.Open(new SaveFolder(Folder).List());
            }
        }
    }

    // ASSUMPTION: a save is taken on foot in the bay, the only place a wreck is broken. A flight or a wreck being
    // drawn in is over in seconds, and the save waits for it.
    private void Save()
    {
        if (Hangar.State != ShuttleState.Parked)
        {
            Hangar.Cockpit.Say("Leave the shuttle to save the game");
            return;
        }

        if (!ReadyRing(true))
        {
            return;
        }

        if (Bay.GetChildren().OfType<WreckDraw>().Any())
        {
            Say("Wait for the jaws to draw the wreck in, then save");
            return;
        }

        try
        {
            var slot = new SaveFolder(Folder).Write(GameSaves.Of(this, DateTime.Now));
            Say($"Game saved on day {slot.Day}");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Say($"Could not save: {e.Message}");
        }
    }

    private bool ReadyRing(bool saving)
    {
        if (saving && Ring.IsBuildFailed)
        {
            Say("The ring failed to load; load another save instead");
            return false;
        }

        if (!Ring.IsBuilding)
        {
            return true;
        }

        Say("Wait for the ring to finish loading, then save or load");
        return false;
    }

    private void Load(SaveSlot slot)
    {
        List.Close();
        if (!ReadyRing(false))
        {
            return;
        }

        try
        {
            var game = SaveFolder.Read(slot);
            // Deferred, because the list that asked belongs to the bay that goes.
            Callable.From(() => Reload(game)).CallDeferred();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Say($"Could not load: {e.Message}");
        }
    }

    private void Reload(SavedGame game) => _ = BayReload.Replace(this, game);

    /// <summary>Puts <paramref name="notice"/> on the screen for a while.</summary>
    public void Say(string notice) => Bay.Hud.ShowRescue(notice, _noticeSeconds);
}
