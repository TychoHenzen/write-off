using System;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The checks of how a hauler's fitting is drawn that need no scene: how much of its box the drawing fills, what it
/// looks like where the assets repository is missing, and which way a chair faces.
/// </summary>
public static class FittingChecks
{
    public const float Tolerance = 0.01f;

    /// <summary>Checks that <paramref name="mesh"/> fills <paramref name="least"/> or more of its part's box.</summary>
    public static void ExpectFills(Part part, ArrayMesh mesh, float least)
    {
        var share = mesh.GetAabb().Size / part.Shape.Bounds().Size.ToGodot();
        var smallest = Mathf.Min(share.X, Mathf.Min(share.Y, share.Z));
        var largest = Mathf.Max(share.X, Mathf.Max(share.Y, share.Z));
        SmokeChecks.ExpectAbove(smallest, least, $"how much of its box {part.Id} fills");
        SmokeChecks.ExpectBelow(largest, 1 + Tolerance, $"how far {part.Id} sticks out of its box");
    }

    /// <summary>
    /// Checks the look <see cref="BoxModel"/> promises where its files are missing: the part is its plain box, which
    /// fills its own box and wears no skin of the assets repository.
    /// </summary>
    public static void ExpectPlainBox(Part part, ArrayMesh mesh)
    {
        var skin = mesh.SurfaceGetMaterial(0).ResourcePath;
        var art = skin.StartsWith("res://Assets/", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(art, false, $"whether {part.Id} wears a skin of the assets repository");
        ExpectFills(part, mesh, 1 - Tolerance);
    }

    /// <summary>Checks that a console of the chair's own room stands ahead of the chair, toward the bow.</summary>
    public static void ExpectConsoleAhead(StructureGraph graph, Part chair)
    {
        var room = chair.Id.Value[..chair.Id.Value.IndexOf('-', StringComparison.Ordinal)];
        var ahead = graph.Parts.Where(part => part.Look == "console"
            && part.Id.Value.StartsWith($"{room}-", StringComparison.Ordinal))
            .Any(console => console.Shape.Bounds().Center.Z < chair.Shape.Bounds().Center.Z);
        SmokeChecks.ExpectEqual(ahead, true, $"whether a console of the bridge stands ahead of {chair.Id}");
    }
}
