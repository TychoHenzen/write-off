using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// The suit's tool hand: the tool that is out, the joint in the crosshair, and the work done on it so far. The
/// interface feeds it one physics tick at a time and applies the cuts it returns.
/// </summary>
public sealed class ToolHand
{
    private readonly ToolTunables _tunables;

    public ToolHand(ToolTunables tunables) => _tunables = tunables;

    public ToolSelection Selection { get; private set; } = ToolSelection.Start;

    /// <summary>
    /// The piece in the crosshair, or null when the crosshair is on nothing of the ship within reach.
    /// </summary>
    public Piece? AimedPiece { get; private set; }

    /// <summary>The joint in the crosshair, or null when none lies within the pick radius of the aim.</summary>
    public Joint? Target { get; private set; }

    /// <summary>
    /// What the selected tool would do to the target, or null when it cannot undo that kind of joint.
    /// </summary>
    public SeverJob? Job { get; private set; }

    /// <summary>The work on the job so far, or null while the use key is up.</summary>
    public WorkProgress? Progress { get; private set; }

    /// <summary>How far from the suit the tools work, in metres.</summary>
    public float Reach => _tunables.Reach;

    /// <summary>Changes the tool for a selection action. Other actions change nothing.</summary>
    public void Press(string action) => Selection = Selection.After(action);

    /// <summary>
    /// One tick with the crosshair on <paramref name="aim"/>, and the use key held for <paramref name="heldSeconds"/>
    /// of it, 0 when the key is up. Letting go, or moving to another joint or tool, loses the work so far.
    /// </summary>
    /// <returns>The cut, once the tool has been held on the joint long enough; otherwise null.</returns>
    public Severance? Step(StructureGraph graph, Aim? aim, float heldSeconds)
    {
        Retarget(graph, aim);
        Progress = Job is null || heldSeconds <= 0 ? null : WorkProgress.Advance(Progress, Job, heldSeconds);
        return Progress is { Done: true } ? Finish(graph) : null;
    }

    private void Retarget(StructureGraph graph, Aim? aim)
    {
        AimedPiece = aim is null ? null : graph.PieceOf(aim.Part);
        Target = aim is null ? null : JointPicker.Nearest(graph, aim, _tunables.PickRadius);
        Job = Target is null ? null : SeverJob.For(Selection, Target, _tunables);
    }

    private Severance Finish(StructureGraph graph)
    {
        var job = Progress!.Job;
        Progress = null;
        return Severing.Sever(graph, job.Joint, job.Slag);
    }
}
