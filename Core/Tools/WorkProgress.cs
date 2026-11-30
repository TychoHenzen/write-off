namespace WriteOff.Core.Tools;

/// <summary>How long the player has held a tool on one job.</summary>
public sealed record WorkProgress(ToolJob Job, float Seconds)
{
    /// <summary>How far along the job is, from 0 to 1.</summary>
    public float Fraction => MathF.Min(1, Seconds / Job.Seconds);

    /// <summary>Whether the tool has been held long enough to finish the job.</summary>
    public bool Done => Seconds >= Job.Seconds;

    /// <summary>
    /// Holds the tool on <paramref name="job"/> for <paramref name="delta"/> seconds more. Work on any other job, a
    /// different joint, plane or tool, is lost: the new job starts from zero.
    /// </summary>
    public static WorkProgress Advance(WorkProgress? current, ToolJob job, float delta) =>
        new(job, (current?.Job == job ? current.Seconds : 0) + delta);
}
