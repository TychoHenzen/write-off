using Godot;

namespace WriteOff.Game.Player;

/// <summary>The grapple's tether, drawn as a line in the world's frame from the suit's hand to the hook.</summary>
public partial class TetherLine : MeshInstance3D
{
    // Where the line leaves the suit, in the camera's frame: a little right of and below the eye.
    private static readonly Vector3 HandOffset = new(0.25f, -0.3f, -0.3f);

    private readonly ImmediateMesh _mesh = new();

    [Export]
    public Camera3D Camera { get; set; } = null!;

    public override void _Ready()
    {
        TopLevel = true;
        Mesh = _mesh;
    }

    /// <summary>Draws the line to <paramref name="hook"/>, a point in the world, until the next call.</summary>
    public void Show(Vector3 hook)
    {
        _mesh.ClearSurfaces();
        _mesh.SurfaceBegin(Mesh.PrimitiveType.Lines);
        _mesh.SurfaceAddVertex(Camera.GlobalTransform * HandOffset);
        _mesh.SurfaceAddVertex(hook);
        _mesh.SurfaceEnd();
    }

    /// <summary>Takes the line away.</summary>
    public void Clear() => _mesh.ClearSurfaces();
}
