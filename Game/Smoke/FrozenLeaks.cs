using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// What the scripted checks expect of pipes that leaked in the ring: each is drawn with a lump of frozen fluid that
/// gathers at one spot of the pipe and stands out from it, and with nothing drawn over the rest of the pipe.
/// </summary>
public static class FrozenLeaks
{
    // The frozen fluid runs along no more than this share of its pipe, and is at least this many times as wide as the
    // pipe.
    private const float MostOfLength = 0.4f;
    private const float LeastWidth = 1.5f;

    public static void Expect(ShipView ship, IReadOnlyList<Part> pipes)
    {
        var ice = ship.Art.FrozenLeak ?? throw new InvalidOperationException("The bay draws no frozen leak.");
        var leaks = pipes.Select(pipe => new Leak(pipe, MeshOf(ship, pipe.Id), ice)).ToList();
        var drawn = leaks.Count(leak => leak.Ice is not null);
        SmokeChecks.ExpectEqual(drawn, pipes.Count, "the pipes drawn with frozen fluid around their leak");
        var gathered = leaks.Count(Gathered);
        SmokeChecks.ExpectEqual(gathered, pipes.Count, "the pipes whose frozen fluid gathers at one spot");
        var proud = leaks.Count(StandsOut);
        SmokeChecks.ExpectEqual(proud, pipes.Count, "the pipes whose frozen fluid stands out from them");
        var bare = leaks.Count(leak => leak.Mesh.MaterialOverlay is null);
        SmokeChecks.ExpectEqual(bare, pipes.Count, "the pipes drawn bare away from their leak");
    }

    private static bool Gathered(Leak leak) =>
        leak.Ice is { } ice && ice.Size.Dot(leak.Along) < leak.Pipe.Size.Dot(leak.Along) * MostOfLength;

    // A pipe runs level, so across it is level too, square to its length.
    private static bool StandsOut(Leak leak)
    {
        var across = Vector3.Up.Cross(leak.Along).Abs();
        return leak.Ice is { } ice && ice.Size.Dot(across) > leak.Pipe.Size.Dot(across) * LeastWidth;
    }

    private static MeshInstance3D MeshOf(ShipView ship, PartId part) => PartNodes.MeshOf(ship.Bodies.Of(part), part);

    /// <summary>A pipe's box and mesh, and the box around the frozen fluid drawn on it, or null when none is.</summary>
    private sealed record Leak
    {
        public Leak(Part pipe, MeshInstance3D mesh, Material ice)
        {
            var bounds = pipe.Shape.Bounds();
            var size = bounds.Size.ToGodot();
            Pipe = new Aabb(bounds.Center.ToGodot() - (size / 2), size);
            Mesh = mesh;
            Along = size.X >= size.Z ? Vector3.Right : Vector3.Back;
            var surface = Enumerable.Range(0, mesh.Mesh.GetSurfaceCount())
                .FirstOrDefault(index => mesh.Mesh.SurfaceGetMaterial(index) == ice, -1);
            Ice = surface < 0 ? null : Around(((ArrayMesh)mesh.Mesh).SurfaceGetArrays(surface));
        }

        public Aabb Pipe { get; }

        public MeshInstance3D Mesh { get; }

        public Vector3 Along { get; }

        public Aabb? Ice { get; }

        private static Aabb Around(Godot.Collections.Array arrays)
        {
            var points = arrays[(int)Godot.Mesh.ArrayType.Vertex].AsVector3Array();
            return points.Aggregate(new Aabb(points[0], Vector3.Zero), (box, point) => box.Expand(point));
        }
    }
}
