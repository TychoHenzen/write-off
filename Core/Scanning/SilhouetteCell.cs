namespace WriteOff.Core.Scanning;

/// <summary>What a cell of a wreck's drawn silhouette shows.</summary>
public enum SilhouetteCell
{
    /// <summary>No part of the wreck lies within the blur of the cell.</summary>
    Clear,

    /// <summary>The wreck's edge lies within the blur of the cell, so the cell may or may not be hull.</summary>
    Maybe,

    /// <summary>The wreck fills the cell and everything within the blur of it, so the cell is hull for sure.</summary>
    Hull,
}
