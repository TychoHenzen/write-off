using System.Collections.Generic;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>Builds fixed bay structure, such as the walls or the jaws: one static body with a box per slab.</summary>
public static class BayShell
{
    public static StaticBody3D Build(string name, IEnumerable<Box> slabs, Material material)
    {
        var body = new StaticBody3D { Name = name };
        foreach (var slab in slabs)
        {
            var position = slab.Center.ToGodot();
            var size = slab.Size.ToGodot();
            body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = size }, Position = position });
            var mesh = new BoxMesh { Size = size, Material = material };
            body.AddChild(new MeshInstance3D { Mesh = mesh, Position = position });
        }

        return body;
    }
}
