namespace WriteOff.Core.Tools;

/// <summary>How the cutter works.</summary>
public enum CutterMode
{
    /// <summary>A slow, clean cut that leaves no slag.</summary>
    Precision,

    /// <summary>A fast cut that leaves slag on both parts, which lowers their grade.</summary>
    Lance,
}
