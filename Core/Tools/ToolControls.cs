namespace WriteOff.Core.Tools;

/// <summary>The input actions the tools read. The controls file must bind each one.</summary>
public static class ToolControls
{
    /// <summary>Held to work the selected tool on the joint in the crosshair.</summary>
    public const string UseTool = "use_tool";

    public const string SelectDriver = "select_driver";

    public const string SelectCutter = "select_cutter";

    /// <summary>Selects the cutter and switches it between precision and lance.</summary>
    public const string SwitchCutterMode = "switch_cutter_mode";

    /// <summary>The actions that change the selected tool, each a single press.</summary>
    public static IReadOnlyList<string> Selections { get; } = [SelectDriver, SelectCutter, SwitchCutterMode];

    public static IReadOnlyList<string> Actions { get; } = [UseTool, .. Selections];
}
