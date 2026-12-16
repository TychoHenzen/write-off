using System.Numerics;
using WriteOff.Core.Geometry;

namespace WriteOff.Core.Ships;

/// <summary>
/// Where the air of a room that blew out leaves the ship: the hole the cut opens, and the way the air goes. All
/// positions are in metres in the ship's frame.
/// </summary>
/// <param name="Center">The middle of the hole.</param>
/// <param name="Outward">The unit vector the air leaves along.</param>
/// <param name="Size">The hole's size along each axis, zero when the cut opens no hole.</param>
/// <param name="Plate">The plate of the room's shell that the air tears off, or null when it tears none.</param>
public readonly record struct Opening(Vector3 Center, Vector3 Outward, Vector3 Size, PartId? Plate)
{
    private static readonly Vector3[] Axes = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];

    /// <summary>The opening that <paramref name="cut"/>, which blew a room out, leaves.</summary>
    // ASSUMPTION: the air tears off a whole plate of the room's shell, so the hole is that plate's footprint, and the
    // air leaves along the axis of the room's face that the hole lies in. A cut of two frames leaves no hole.
    public static Opening Of(Severance cut)
    {
        var plate = PlateOf(cut);
        var hole = plate is null ? new Box(cut.Severed.Position, Vector3.Zero) : plate.Shape.Bounds();
        return new Opening(hole.Center, FaceOf(cut.BlownSpaces[0], hole.Center), hole.Size, plate?.Id);
    }

    /// <summary>Whether <paramref name="at"/> lies straight in front of the hole, on the room's side of it.</summary>
    public bool Fronts(Vector3 at)
    {
        var overshoot = (Vector3.Abs(at - Center) * 2) - Size;
        var across = Vector3.One - Vector3.Abs(Outward);
        return Vector3.Dot(across, Vector3.Max(overshoot, Vector3.Zero)) <= 0;
    }

    /// <summary>
    /// The unit direction the air drives what floats at <paramref name="at"/> inside the room: to the hole.
    /// </summary>
    public Vector3 Through(Vector3 at) => Unit(Center - at, Outward);

    /// <summary>
    /// The unit direction the air drives what floats at <paramref name="at"/> outside the room: out and away from the
    /// hole.
    /// </summary>
    public Vector3 Away(Vector3 at) => Unit(Outward + Unit(at - Center, Vector3.Zero), Outward);

    // The plate of the room's shell that the joint held, when it joined two parts of the shell: an inner wall's
    // furniture bolted to the deck is no part of it, so a cut there tears no plate off.
    private static Part? PlateOf(Severance cut)
    {
        Part[] held = [cut.Graph.Part(cut.Severed.A), cut.Graph.Part(cut.Severed.B)];
        return held.Any(part => part.Kind == PartKind.Component)
            ? null
            : held.FirstOrDefault(part => part.Kind == PartKind.Plate && part.Indoors.Any(cut.BlownSpaces.Contains));
    }

    // The unit vector out of the face of the room that is nearest to the point.
    private static Vector3 FaceOf(Box room, Vector3 at)
    {
        var offset = (at - room.Center) / (room.Size / 2);
        var face = Axes.MaxBy(axis => MathF.Abs(Vector3.Dot(offset, axis)));
        return Vector3.Dot(offset, face) < 0 ? -face : face;
    }

    private static Vector3 Unit(Vector3 direction, Vector3 otherwise) =>
        direction.LengthSquared() > 0 ? Vector3.Normalize(direction) : otherwise;
}
