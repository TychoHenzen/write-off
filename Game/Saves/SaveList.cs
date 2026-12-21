using System;
using System.Collections.Generic;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Game.Common;
using WriteOff.Game.Feedback;

namespace WriteOff.Game.Saves;

/// <summary>
/// The list of saves the player picks one from, newest first, over a paused game. Enter or a double click loads the
/// one picked, and Escape or the load key puts the list away.
/// </summary>
public partial class SaveList : CanvasLayer
{
    private IReadOnlyList<SaveSlot> _slots = [];

    [Export]
    public FormShield Shield { get; set; } = null!;

    [Export]
    public ItemList Entries { get; set; } = null!;

    /// <summary>The line that shows while there is nothing to pick.</summary>
    [Export]
    public Label Empty { get; set; } = null!;

    /// <summary>Raised with the save the player picked.</summary>
    public event Action<SaveSlot>? Picked;

    public bool IsOpen => Shield.Visible;

    public override void _Ready() => Entries.ItemActivated += index => Picked?.Invoke(_slots[(int)index]);

    public void Open(IReadOnlyList<SaveSlot> slots)
    {
        _slots = slots;
        Entries.Clear();
        foreach (var slot in slots)
        {
            Entries.AddItem(slot.Label);
        }

        Empty.Visible = slots.Count == 0;
        Shield.Raise();
        Entries.GrabFocus();
        if (slots.Count > 0)
        {
            Entries.Select(0);
        }
    }

    public void Close() => Shield.Lower();

    // Before the shield's controls, which would otherwise keep the keys that put the list away.
    public override void _Input(InputEvent @event)
    {
        if (IsOpen && (@event.IsActionPressed("ui_cancel") || @event.IsActionPressed(UiActions.LoadGame)))
        {
            GetViewport().SetInputAsHandled();
            Close();
        }
    }
}
