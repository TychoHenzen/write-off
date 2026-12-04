using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Player;

/// <summary>
/// The cutter's mark on the hull, which shows the cut the use key will make before it is made. A slice takes the line
/// mesh, one metre long along its X axis, laid flat on the plate along the cut. A joint takes the ring mesh, set on the
/// joint. The scene has one mark for each cutter mode, and its meshes give that mode its look. The mark fills in as
/// the work goes on, so the player sees the cut happen along it.
/// </summary>
public partial class CutMark : MeshInstance3D
{
    /// <summary>The group every cut mark joins.</summary>
    public const string Group = "cut_marks";

    // The shader parameters each draw sets: the line's length in metres, and the share of the work done.
    private static readonly StringName Span = "span";
    private static readonly StringName Progress = "progress";

    [Export]
    public Mesh LineMesh { get; set; } = null!;

    [Export]
    public Mesh RingMesh { get; set; } = null!;

    public override void _Ready()
    {
        TopLevel = true;
        AddToGroup(Group);
    }

    /// <summary>
    /// Shows what <paramref name="hand"/> will cut on <paramref name="ship"/>: a ring on the joint it takes, or a line
    /// along the slice it makes. Hides the mark when it cuts nothing.
    /// </summary>
    public void Track(ToolHand hand, ShipView ship)
    {
        Hide();
        if (hand.Selection.MarkedJoint(hand.Target) is { } joint)
        {
            Draw(RingMesh, new Transform3D(Basis.Identity, InWorld(ship.Bodies.Of(joint.A), joint.Position)));
        }

        if (hand.Job is SliceJob job && hand.SliceLine is { } line)
        {
            Lay(ship.Bodies.Of(job.Slice.Part), line);
        }

        SetInstanceShaderParameter(Progress, Done(hand));
    }

    private static float Done(ToolHand hand) => hand.Progress?.Fraction ?? 0;

    // A body's local frame is the ship's frame, so a part's body carries a point in the ship's frame into the world.
    private static Vector3 InWorld(Node3D body, System.Numerics.Vector3 point) => body.ToGlobal(point.ToGodot());

    // The line mesh's X axis runs along the cut and its Z axis out of the face, so it lies flat on the plate.
    private void Lay(Node3D body, SliceLine line)
    {
        var from = InWorld(body, line.From);
        var along = InWorld(body, line.To) - from;
        var facing = (body.GlobalBasis * line.Facing.ToGodot()).Normalized();
        Draw(LineMesh, new Transform3D(new Basis(along, facing.Cross(along.Normalized()), facing), from + (along / 2)));
        SetInstanceShaderParameter(Span, along.Length());
    }

    private void Draw(Mesh mesh, Transform3D place)
    {
        Mesh = mesh;
        GlobalTransform = place;
        Show();
    }
}
