using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Gives a mark's pass the spaces the hull closes in that its parts border, through the uniforms of
/// <c>Outdoors.gdshaderinc</c>, so a pass that draws the years in the ring leaves bare the surface that faces into
/// them, as <see cref="Weathering"/> says. A pass whose shader leaves that file out ignores them.
/// </summary>
public static class PassIndoors
{
    /// <summary>How many spaces a pass can take: the length of the shaders' arrays.</summary>
    public const int Most = 4;

    public const string Count = "indoors";

    public const string Low = "indoor_low";

    public const string High = "indoor_high";

    /// <exception cref="ArgumentException">The part borders more spaces than a pass can take.</exception>
    public static void Give(Material pass, IReadOnlyList<Box> indoors)
    {
        if (indoors.Count > Most)
        {
            var message = $"A pass can take at most {Most} spaces, not {indoors.Count}.";
            throw new ArgumentException(message, nameof(indoors));
        }

        if (pass is not ShaderMaterial shader)
        {
            return;
        }

        shader.SetShaderParameter(Count, indoors.Count);
        shader.SetShaderParameter(Low, Corners(indoors, -0.5f));
        shader.SetShaderParameter(High, Corners(indoors, 0.5f));
        shader.SetShaderParameter("indoor_reach", Weathering.Reach);
    }

    /// <summary>A name for <paramref name="indoors"/> that two lists of the same spaces share.</summary>
    public static string Key(IEnumerable<Box> indoors) => string.Join(
        ' ',
        indoors.Select(box => string.Create(CultureInfo.InvariantCulture, $"{box.Center:R}/{box.Size:R}")));

    // The corner of each space half its size toward `half`, and the arrays' unused places left at the origin.
    private static Vector3[] Corners(IReadOnlyList<Box> indoors, float half) =>
        [.. Enumerable.Range(0, Most).Select(at => at < indoors.Count ? Corner(indoors[at], half) : Vector3.Zero)];

    private static Vector3 Corner(Box space, float half) => (space.Center + (space.Size * half)).ToGodot();
}
