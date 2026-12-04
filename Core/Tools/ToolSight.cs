using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// What the selected tool would work on: the joint it takes, if any, the job it would do, and the line a slice would
/// run along.
/// </summary>
internal sealed record ToolSight(Joint? Target, ToolJob? Job, SliceLine? Line)
{
    /// <summary>Nothing to take and nothing to do.</summary>
    public static ToolSight None { get; } = new ToolSight(null, null, null);

    /// <summary>A job on the aimed part as a whole, which takes no joint.</summary>
    public static ToolSight Doing(ToolJob? job) => new(null, job, null);

    /// <summary>A job that takes <paramref name="target"/>.</summary>
    public static ToolSight Taking(Joint target, ToolJob? job) => new(target, job, null);

    /// <summary>A slice that will run along <paramref name="line"/>.</summary>
    public static ToolSight SliceAlong(SliceJob job, SliceLine line) => new(null, job, line);
}
