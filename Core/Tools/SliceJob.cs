using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>One plate for the cutter to slice: the plane, how long it takes and the slag it leaves.</summary>
/// <param name="Slice">The part and the plane the cut runs along.</param>
/// <param name="Seconds">How long the cutter must be held on it.</param>
/// <param name="Slag">The slag the cut leaves, in kg, 0 for a clean one.</param>
public sealed record SliceJob(PartSlice Slice, float Seconds, double Slag) : ToolJob(Seconds, Slag)
{
    /// <summary>
    /// The job for <paramref name="tool"/> on <paramref name="cut"/>, or null when the cutter is not out or the smaller
    /// half would be under the minimum area. The time grows with the length of the cut; only the lance leaves slag.
    /// </summary>
    public static SliceJob? For(ToolSelection tool, PlateCut cut, ToolTunables tunables)
    {
        var slicing = tunables.Cutter.Slice;
        if (tool.Tool != ToolKind.Cutter || cut.SmallerArea < slicing.MinArea)
        {
            return null;
        }

        var (perMetre, slag) = tool.Mode == CutterMode.Precision
            ? (slicing.Precision, 0)
            : (slicing.Lance, tunables.Cutter.LanceSlag);
        return new SliceJob(cut.Slice, cut.Halves.Length * perMetre, slag);
    }

    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    public override Sliced Perform(StructureGraph graph) => Slicing.Slice(graph, this.Slice, this.Slag);
}
