namespace WriteOff.Core.Ships;

/// <summary>How two parts are held together. The driver undoes bolts and clips; only a cut severs a weld.</summary>
public enum JointKind
{
    Weld,
    Bolt,
    Clip,
}
