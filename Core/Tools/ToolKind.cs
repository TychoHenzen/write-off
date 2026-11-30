namespace WriteOff.Core.Tools;

/// <summary>The suit's hand tools.</summary>
public enum ToolKind
{
    /// <summary>Undoes bolts and clips and leaves both parts intact. It cannot undo a weld.</summary>
    Driver,

    /// <summary>Cuts through any joint, or slices a plate, in its precision or its lance mode.</summary>
    Cutter,

    /// <summary>Hooks free pieces on a tether to pull, swing and throw them. It cuts nothing.</summary>
    Grapple,

    /// <summary>Pumps the fluids out of the aimed part into the tank farm. It cuts nothing.</summary>
    DrainKit,
}
