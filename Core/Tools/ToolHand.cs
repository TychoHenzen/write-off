using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;

namespace WriteOff.Core.Tools;

/// <summary>
/// The suit's tool hand: the tool that is out, what is in the crosshair, and the work done on it so far. The interface
/// feeds it one physics tick at a time and applies the changes it returns. The drain kit's hose runs to the tank farm.
/// </summary>
public sealed class ToolHand
{
    private readonly JobPicker _picker;
    private readonly TankFarm _tanks;

    public ToolHand(ToolTunables tunables, GrappleTunables grapple, TankFarm tanks)
    {
        Reach = tunables.Reach;
        _picker = new JobPicker(tunables);
        _tanks = tanks;
        Grapple = new Grapple(grapple);
    }

    public ToolSelection Selection { get; private set; } = ToolSelection.Start;

    /// <summary>The grapple, which works apart from the joint tools while it is out.</summary>
    public Grapple Grapple { get; }

    /// <summary>The piece in the crosshair, or null when nothing of the ship is there within reach.</summary>
    public Piece? AimedPiece { get; private set; }

    /// <summary>The joint in the crosshair, or null when none lies within the pick radius of the aim.</summary>
    public Joint? Target { get; private set; }

    /// <summary>
    /// What the selected tool would do: undo the target joint, slice the aimed plate when no joint is near, or drain
    /// the aimed part. Null when it can do none of these.
    /// </summary>
    public ToolJob? Job { get; private set; }

    /// <summary>The work on the job so far, or null while the use key is up.</summary>
    public WorkProgress? Progress { get; private set; }

    /// <summary>How far from the suit the tools work, in metres.</summary>
    public float Reach { get; }

    /// <summary>
    /// Changes the tool for a selection action, and turns the reel for a reel action while the grapple is out. Other
    /// actions change nothing. Putting the grapple away lets go of its piece.
    /// </summary>
    public void Press(string action)
    {
        Selection = Selection.After(action);
        if (Selection.Tool != ToolKind.Grapple)
        {
            Grapple.Release();
            return;
        }

        Grapple.Reel(ToolControls.ReelNotches(action));
    }

    /// <summary>
    /// One tick with the crosshair on <paramref name="aim"/>, and the use key held for <paramref name="heldSeconds"/>
    /// of it, 0 when the key is up. Letting go, or moving to another job or tool, loses the work so far. With the
    /// grapple out, the joint tools see nothing.
    /// </summary>
    /// <returns>The change once the job is done, drained fluids already in the tanks; otherwise null.</returns>
    public ShipChange? Step(StructureGraph graph, Aim? aim, float heldSeconds)
    {
        Retarget(graph, Selection.Tool == ToolKind.Grapple ? null : aim);
        Progress = Job is null || heldSeconds <= 0 ? null : WorkProgress.Advance(Progress, Job, heldSeconds);
        return Progress is { Done: true } ? Finish(graph) : null;
    }

    private void Retarget(StructureGraph graph, Aim? aim)
    {
        AimedPiece = aim is null ? null : graph.PieceOf(aim.Part);
        (Target, Job) = aim is null ? ToolSight.None : _picker.Pick(graph, Steady(aim), Selection);
    }

    // While the use key stays down on one part, the slice keeps the plane it started on, so drifting loses no work.
    private Aim Steady(Aim aim) =>
        Progress?.Job is SliceJob going && going.Slice.Part == aim.Part ? aim with { Slice = going.Slice } : aim;

    private ShipChange Finish(StructureGraph graph)
    {
        var job = Progress!.Job;
        Progress = null;
        var change = job.Perform(graph);
        if (change is Drained drained)
        {
            _tanks.Pump(drained.Fluids);
        }

        return change;
    }
}
