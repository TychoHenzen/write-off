using Godot;

namespace WriteOff.Game.Player;

/// <summary>
/// The cutter's mark on the hull, which shows a cut to come. A slice takes the line mesh, one metre long along its Z
/// axis, stretched along the cut. A joint takes the joint mesh, set on the joint. The scene has one mark for each
/// cutter mode, and its meshes give that mode its look.
/// </summary>
public partial class CutMark : MeshInstance3D
{
    /// <summary>The group every cut mark joins.</summary>
    public const string Group = "cut_marks";

    [Export]
    public Mesh LineMesh { get; set; } = null!;

    [Export]
    public Mesh JointMesh { get; set; } = null!;

    public override void _Ready()
    {
        TopLevel = true;
        AddToGroup(Group);
    }

    /// <summary>Shows the mark from <paramref name="from"/> to <paramref name="to"/>, points in the world.</summary>
    public void Span(Vector3 from, Vector3 to)
    {
        var along = to - from;
        var turn = new Basis(new Quaternion(Vector3.Back, along.Normalized()));
        var stretch = Basis.FromScale(new Vector3(1, 1, along.Length()));
        Draw(LineMesh, new Transform3D(turn * stretch, (from + to) / 2));
    }

    /// <summary>Shows the mark on a joint at <paramref name="at"/>, a point in the world.</summary>
    public void Pin(Vector3 at) => Draw(JointMesh, new Transform3D(Basis.Identity, at));

    private void Draw(Mesh mesh, Transform3D place)
    {
        Mesh = mesh;
        GlobalTransform = place;
        Show();
    }
}
