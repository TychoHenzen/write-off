using System.Linq;
using WriteOff.Core.Controls;
using WriteOff.Game.Common;

namespace WriteOff.Game.Hud;

/// <summary>Groups the full control list into the actions a player can look up on demand.</summary>
public static class ControlsSheet
{
    private static readonly (string Heading, string Prefix)[] Sections =
    [
        ("Suit movement", "thrust_"),
        ("Tools", "select_"),
        ("Tool actions", "use_tool"),
        ("Shuttle", "shuttle_"),
        ("Station", "station_"),
        ("Interface", ""),
    ];

    /// <summary>Returns every listed binding under a concise category heading.</summary>
    public static string Of(ControlBindings controls) => string.Join('\n', Sections
        .Select(section => Section(controls, section.Heading, section.Prefix))
        .Where(section => section.Length > 0));

    private static string Section(ControlBindings controls, string heading, string prefix)
    {
        var actions = controls.Listed.Where(action => Belongs(action.Action, prefix)).ToArray();
        return actions.Length == 0 ? string.Empty : $"{heading}\n{string.Join('\n', actions
            .Select(action => $"{InputBindings.Describe(action)}    {action.Label}"))}";
    }

    private static bool Belongs(string action, string prefix) => prefix switch
    {
        "thrust_" => action.StartsWith("thrust_", System.StringComparison.Ordinal)
            || action.StartsWith("roll_", System.StringComparison.Ordinal) || action == "brake",
        "select_" => action.StartsWith("select_", System.StringComparison.Ordinal),
        "use_tool" => action is "use_tool" or "switch_cutter_mode" or "throw_piece" or "reel_in" or "reel_out",
        "shuttle_" => action.StartsWith("shuttle_", System.StringComparison.Ordinal)
            || action is "board_shuttle" or "launch_shuttle" or "long_range_scan" or "close_pass"
            or "tow_lock" or "tow_pulse" or "tow_release" or "field_strip",
        "station_" => action is "end_day" or "next_hauler" or "clear_berth" or "use_medical_treatment",
        _ => !Belongs(action, "thrust_") && !Belongs(action, "select_")
            && !Belongs(action, "use_tool") && !Belongs(action, "shuttle_") && !Belongs(action, "station_"),
    };
}
