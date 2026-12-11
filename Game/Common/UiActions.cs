using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>The input actions the interface reads, on top of the ones Core's controls ask about.</summary>
public static class UiActions
{
    public static readonly StringName ReleaseMouse = "release_mouse";
    public static readonly StringName ToggleHelp = "toggle_help";
    public static readonly StringName ToggleStructureOverlay = "toggle_structure_overlay";
    public static readonly StringName ToggleMaterialOverlay = "toggle_material_overlay";
    public static readonly StringName SendFeedback = "send_feedback";
    public static readonly StringName NextHauler = "next_hauler";
    public static readonly StringName BatchPreview = "batch_preview";
    public static readonly StringName SwitchDiet = "switch_diet";
    public static readonly StringName EndDay = "end_day";

    /// <summary>Every action above. The controls file must bind each one.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        ReleaseMouse, ToggleHelp, ToggleStructureOverlay, ToggleMaterialOverlay, SendFeedback, NextHauler,
        BatchPreview, SwitchDiet, EndDay,
    ];
}
