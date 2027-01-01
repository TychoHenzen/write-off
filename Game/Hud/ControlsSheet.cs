using System.Linq;
using WriteOff.Core.Controls;
using WriteOff.Game.Common;

namespace WriteOff.Game.Hud;

/// <summary>Groups the full control list into the actions a player can look up on demand.</summary>
public static class ControlsSheet
{
    private static readonly (string Heading, string Prefix)[] LeftSections =
    [
        ("Suit movement", "thrust_"),
        ("Tools", "select_"),
        ("Tool actions", "use_tool"),
    ];

    private static readonly (string Heading, string Prefix)[] RightSections =
    [
        ("Shuttle", "shuttle_"),
        ("Station", "station_"),
        ("Interface", ""),
    ];

    /// <summary>Returns movement and EVA tool bindings under category headings.</summary>
    public static string Left(ControlBindings controls) => Build(controls, LeftSections);

    /// <summary>Returns shuttle, station and interface bindings under category headings.</summary>
    public static string Right(ControlBindings controls) => Build(controls, RightSections);

    private static string Build(ControlBindings controls, (string Heading, string Prefix)[] sections) =>
        string.Join('\n', sections.Select(section => Section(controls, section.Heading, section.Prefix)));

    private static string Section(ControlBindings controls, string heading, string prefix)
    {
        var actions = controls.Listed.Where(action => Category(action.Action) == prefix).ToArray();
        return actions.Length == 0 ? string.Empty : $"{heading}\n{string.Join('\n', actions
            .Select(action => $"{InputBindings.Describe(action)}    {action.Label}"))}";
    }

    private static readonly (string Prefix, System.Func<string, bool> Includes)[] Categories =
    [
        ("thrust_", Movement),
        ("select_", action => action.StartsWith("select_", System.StringComparison.Ordinal)),
        ("use_tool", ToolAction),
        ("shuttle_", ShuttleAction),
        ("station_", StationAction),
    ];

    private static string Category(string action) =>
        Categories.FirstOrDefault(category => category.Includes(action)).Prefix ?? "";

    private static bool Movement(string action) => action.StartsWith("thrust_", System.StringComparison.Ordinal)
        || action.StartsWith("roll_", System.StringComparison.Ordinal) || action == "brake";

    private static bool ToolAction(string action) =>
        action is "use_tool" or "switch_cutter_mode" or "throw_piece" or "reel_in" or "reel_out";

    private static bool ShuttleAction(string action) => action.StartsWith("shuttle_", System.StringComparison.Ordinal)
        || action is "board_shuttle" or "launch_shuttle" or "long_range_scan" or "close_pass"
        or "tow_lock" or "tow_pulse" or "tow_release" or "field_strip";

    private static bool StationAction(string action) =>
        action is "end_day" or "next_hauler" or "clear_berth" or "use_medical_treatment";
}
