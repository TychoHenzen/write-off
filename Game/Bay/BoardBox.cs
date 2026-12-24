using Godot;

namespace WriteOff.Game.Bay;

/// <summary>A plain box of the corkboard: a mesh of one material at a place.</summary>
public static class BoardBox
{
    /// <summary>A box of <paramref name="size"/> centred at <paramref name="at"/>, in <paramref name="material"/>.</summary>
    public static MeshInstance3D Of(Vector3 size, Vector3 at, Material material) => new()
    {
        Mesh = new BoxMesh { Size = size },
        Position = at,
        MaterialOverride = material,
    };
}
