using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>The tool in the player's hand, and the mode the cutter is in, kept while another tool is out.</summary>
public sealed record ToolSelection(ToolKind Tool, CutterMode Mode)
{
    /// <summary>The player starts with the driver, and the cutter set to precision.</summary>
    public static ToolSelection Start { get; } = new(ToolKind.Driver, CutterMode.Precision);

    /// <summary>The selection after pressing <paramref name="action"/>. Other actions leave it as it is.</summary>
    public ToolSelection After(string action) => action switch
    {
        ToolControls.SelectDriver => new(ToolKind.Driver, this.Mode),
        ToolControls.SelectCutter => new(ToolKind.Cutter, this.Mode),
        ToolControls.SwitchCutterMode => new(ToolKind.Cutter, Switched(this.Mode)),
        ToolControls.SelectGrapple => new(ToolKind.Grapple, this.Mode),
        ToolControls.SelectDrainKit => new(ToolKind.DrainKit, this.Mode),
        _ => this,
    };

    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    /// <summary>
    /// <paramref name="target"/> while the cutter is out, because only the cutter marks the joint it will cut.
    /// </summary>
    public Joint? MarkedJoint(Joint? target) => this.Tool == ToolKind.Cutter ? target : null;

    private static CutterMode Switched(CutterMode mode) =>
        mode == CutterMode.Precision ? CutterMode.Lance : CutterMode.Precision;
}
