using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>Owns gameplay input while a non-pausing overlay is open.</summary>
public partial class InputOwnership : Node
{
    private readonly HashSet<string> _overlays = [];
    private bool _restorePointer;
    private bool _suppressReleaseMouse;
    private static InputOwnership Current =>
        ((SceneTree)Engine.GetMainLoop()).Root.GetNode<InputOwnership>("/root/InputOwnership");

    /// <summary>Whether gameplay may consume held or unhandled input.</summary>
    public static bool GameplayEnabled => Current._overlays.Count == 0;

    /// <summary>Whether the action that closed an overlay must not reach mouse look.</summary>
    public static bool SuppressReleaseMouse => Current._suppressReleaseMouse;

    /// <summary>Claims input for <paramref name="overlay"/> without pausing simulation.</summary>
    public static void Open(string overlay)
    {
        var current = Current;
        if (current._overlays.Count == 0)
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }

        current._restorePointer = false;
        current._overlays.Add(overlay);
    }

    /// <summary>Returns input ownership to gameplay when <paramref name="overlay"/> closes.</summary>
    public static void Close(string overlay)
    {
        var current = Current;
        current._overlays.Remove(overlay);
        if (current._overlays.Count == 0)
        {
            current._restorePointer = true;
            current._suppressReleaseMouse = true;
            current.CallDeferred(nameof(RestorePointer));
        }
    }

    public override void _Ready() => SetProcess(true);

    public override void _Process(double delta)
    {
        if (_restorePointer && _overlays.Count == 0)
        {
            Input.MouseMode = MouseLook.Held;
            _restorePointer = false;
        }

        if (_suppressReleaseMouse && !Input.IsActionPressed(UiActions.ReleaseMouse))
        {
            _suppressReleaseMouse = false;
        }
    }

    private void RestorePointer()
    {
        if (_overlays.Count == 0)
        {
            Input.MouseMode = MouseLook.Held;
            _restorePointer = false;
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (GameplayEnabled || @event.IsActionPressed(UiActions.ReleaseMouse)
            || @event.IsActionPressed(UiActions.ToggleHelp) || @event.IsActionPressed(UiActions.RingMap)
            || @event.IsActionPressed(UiActions.ToggleStationStatus)
            || @event.IsActionPressed(UiActions.ToggleStructureOverlay)
            || @event.IsActionPressed(UiActions.ToggleMaterialOverlay))
        {
            return;
        }

        GetViewport().SetInputAsHandled();
    }
}
