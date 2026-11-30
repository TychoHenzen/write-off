namespace WriteOff.Core.Tools;

/// <summary>The suit's hand tools. The drain kit comes later.</summary>
public enum ToolKind
{
    /// <summary>Undoes bolts and clips and leaves both parts intact. It cannot undo a weld.</summary>
    Driver,

    /// <summary>Cuts through any joint, or slices a plate, in its precision or its lance mode.</summary>
    Cutter,

    /// <summary>Hooks free pieces on a tether to pull, swing and throw them. It cuts nothing.</summary>
    Grapple,
}
