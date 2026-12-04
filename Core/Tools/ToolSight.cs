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
}
