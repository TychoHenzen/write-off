namespace WriteOff.Core.Tools;

/// <summary>The input actions the tools read. The controls file must bind each one.</summary>
public static class ToolControls
{
    /// <summary>Held to work the selected tool: on a joint or a plate, or to keep a piece on the grapple.</summary>
    public const string UseTool = "use_tool";

    public const string SelectDriver = "select_driver";

    public const string SelectCutter = "select_cutter";

    /// <summary>Selects the cutter and switches it between precision and lance.</summary>
    public const string SwitchCutterMode = "switch_cutter_mode";

    public const string SelectGrapple = "select_grapple";

    public const string SelectDrainKit = "select_drain_kit";

    /// <summary>Lets the grappled piece go with a shove along the aim.</summary>
    public const string ThrowPiece = "throw_piece";

    /// <summary>One notch of the grapple's reel, taking the tether in.</summary>
    public const string ReelIn = "reel_in";

    /// <summary>One notch of the grapple's reel, paying the tether out.</summary>
    public const string ReelOut = "reel_out";

    /// <summary>The actions that change the selected tool, each a single press.</summary>
    public static IReadOnlyList<string> Selections { get; } =
        [SelectDriver, SelectCutter, SwitchCutterMode, SelectGrapple, SelectDrainKit];

    /// <summary>The single presses the tool hand takes: the selections and the grapple's reel.</summary>
    public static IReadOnlyList<string> Presses { get; } = [.. Selections, ReelIn, ReelOut];

    public static IReadOnlyList<string> Actions { get; } = [UseTool, .. Presses, ThrowPiece];

    /// <summary>How many notches one press of <paramref name="action"/> turns the reel: in is positive.</summary>
    public static int ReelNotches(string action) => action switch
    {
        ReelIn => 1,
        ReelOut => -1,
        _ => 0,
    };
}
