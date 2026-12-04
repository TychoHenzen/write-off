using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>Picks what the selected tool would work on where the crosshair lands.</summary>
internal sealed class JobPicker
{
    private readonly ToolTunables _tunables;

    public JobPicker(ToolTunables tunables) => _tunables = tunables;

    /// <summary>
    /// The joint the tool takes and the job it would do there. The driver and cutter take the nearest joint within
    /// the pick radius; with none that near, the cutter slices the aimed plate. The drain kit takes no joint and
    /// drains the aimed part. The grapple does no job.
    /// </summary>
    public ToolSight Pick(StructureGraph graph, Aim aim, ToolSelection selection)
    {
        if (selection.Tool == ToolKind.DrainKit)
        {
            return new ToolSight(null, DrainJob.For(graph.Part(aim.Part), _tunables.DrainKit), null);
        }

        if (selection.Tool == ToolKind.Grapple)
        {
            return ToolSight.None;
        }

        var target = JointPicker.Nearest(graph, aim, _tunables.PickRadius);
        return target is null
            ? SliceAt(graph, aim, selection)
            : new ToolSight(target, SeverJob.For(selection, target, _tunables), null);
    }

    private ToolSight SliceAt(StructureGraph graph, Aim aim, ToolSelection selection)
    {
        var cut = Slicing.Cut(graph, aim.Slice);
        return cut is not null && SliceJob.For(selection, cut, _tunables) is { } job
            ? new ToolSight(null, job, SliceLine.On(cut, aim.Point))
            : ToolSight.None;
    }
}
