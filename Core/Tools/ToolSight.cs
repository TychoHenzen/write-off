using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>What the selected tool would work on: the joint it takes, if any, and the job it would do.</summary>
internal sealed record ToolSight(Joint? Target, ToolJob? Job)
{
    /// <summary>Nothing to take and nothing to do.</summary>
    public static ToolSight None { get; } = new ToolSight(null, null);
}
