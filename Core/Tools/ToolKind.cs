namespace WriteOff.Core.Tools;

/// <summary>The suit's hand tools for joints. The grapple and the drain kit come later.</summary>
public enum ToolKind
{
    /// <summary>Undoes bolts and clips and leaves both parts intact. It cannot undo a weld.</summary>
    Driver,

    /// <summary>Cuts through any joint, in its precision or its lance mode.</summary>
    Cutter,
}

/// <summary>How the cutter works.</summary>
public enum CutterMode
{
    /// <summary>A slow, clean cut that leaves no slag.</summary>
    Precision,

    /// <summary>A fast cut that leaves slag on both parts, which lowers their grade.</summary>
    Lance,
}
