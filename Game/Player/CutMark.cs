using Godot;

namespace WriteOff.Game.Player;

/// <summary>
/// The cutter's mark on the hull: the scene's mesh, one metre long along its Z axis, stretched along a cut to come.
/// </summary>
public partial class CutMark : MeshInstance3D
{
    /// <summary>The group every cut mark joins.</summary>
    public const string Group = "cut_marks";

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
        GlobalTransform = new Transform3D(turn * stretch, (from + to) / 2);
        Show();
    }
}
