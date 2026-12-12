using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Where two touching parts meet, which is where their joints go.</summary>
internal static class Contact
{
    // Places this close to the middle, in metres, are the middle: a patch barely longer than two insets, as a thing a
    // kit slides over a plate's edge leaves, would otherwise put two joints within a few centimetres of each other.
    private const float AtTheMiddle = 0.01f;

    /// <summary>The space the two boxes share: a flat patch, when they only touch.</summary>
    public static Box Between(PartDefinition first, PartDefinition second)
    {
        var low = Vector3.Max(first.Center - (first.Size / 2), second.Center - (second.Size / 2));
        var high = Vector3.Min(first.Center + (first.Size / 2), second.Center + (second.Size / 2));
        return new Box((low + high) / 2, Vector3.Abs(high - low));
    }

    /// <summary>
    /// Two places along the patch's longest side, <paramref name="inset"/> metres in from its ends, or its middle
    /// when it is too short for two.
    /// </summary>
    public static IReadOnlyList<Vector3> Spread(Box patch, float inset)
    {
        var axis = LongestAxis(patch.Size);
        var reach = (Vector3.Dot(axis, patch.Size) / 2) - inset;
        return reach > AtTheMiddle
            ? [patch.Center - (axis * reach), patch.Center + (axis * reach)]
            : [patch.Center];
    }

    private static Vector3 LongestAxis(Vector3 size) =>
        size.X >= size.Y && size.X >= size.Z ? Vector3.UnitX : size.Y >= size.Z ? Vector3.UnitY : Vector3.UnitZ;
}
