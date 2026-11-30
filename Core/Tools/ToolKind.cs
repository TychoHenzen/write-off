namespace WriteOff.Core.Tools;

/// <summary>The suit's hand tools for joints. The grapple and the drain kit come later.</summary>
public enum ToolKind
{
    /// <summary>Undoes bolts and clips and leaves both parts intact. It cannot undo a weld.</summary>
    Driver,

    /// <summary>Cuts through any joint, in its precision or its lance mode.</summary>
    Cutter,
}
