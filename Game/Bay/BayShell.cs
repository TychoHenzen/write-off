using Godot;
using WriteOff.Core.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>Builds the bay's walls from its layout: one static body with a box shape and mesh per wall.</summary>
public static class BayShell
{
    public static StaticBody3D Build(BayLayout layout, Material material)
    {
        var shell = new StaticBody3D { Name = "Shell" };
        foreach (var wall in layout.Walls())
        {
            var position = wall.Center.ToGodot();
            var size = wall.Size.ToGodot();
            shell.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = size }, Position = position });
            var mesh = new BoxMesh { Size = size, Material = material };
            shell.AddChild(new MeshInstance3D { Mesh = mesh, Position = position });
        }

        return shell;
    }
}
