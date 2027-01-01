using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>Owns gameplay input while a non-pausing overlay is open.</summary>
public partial class InputOwnership : Node
{
    private readonly HashSet<string> _overlays = [];
    private readonly InputRearm _rearm = new();
    private bool _restorePointer;
    private bool _suppressReleaseMouse;
    private static InputOwnership Current =>
        ((SceneTree)Engine.GetMainLoop()).Root.GetNode<InputOwnership>("/root/InputOwnership");

    /// <summary>Whether gameplay may consume held or unhandled input.</summary>
    public static bool GameplayEnabled => Current._overlays.Count == 0;

    public static bool CanUse(StringName action) => GameplayEnabled && Current._rearm.Allows(action);
    public static float Strength(StringName action) => CanUse(action) ? Input.GetActionStrength(action) : 0;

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
            current._rearm.CaptureHeld(OverlayActions);
            current._restorePointer = true;
            current._suppressReleaseMouse = true;
            current.CallDeferred(nameof(RestorePointer));
        }
    }

    public override void _Ready() => SetProcess(true);

    public override void _Process(double delta)
    {
        _rearm.ReleaseIdle();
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

    private static readonly StringName[] OverlayActions =
        [UiActions.ReleaseMouse, UiActions.ToggleHelp, UiActions.RingMap, UiActions.ToggleStationStatus,
        UiActions.ToggleStructureOverlay, UiActions.ToggleMaterialOverlay];

    private static bool OverlayAction(InputEvent input) =>
        System.Array.Exists(OverlayActions, action => input.IsActionPressed(action));

    public override void _Input(InputEvent @event)
    {
        if (OverlayAction(@event) || (GameplayEnabled && !_rearm.Blocks(@event)))
        {
            return;
        }

        GetViewport().SetInputAsHandled();
    }
}
