using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>One joint for the selected tool to undo: how long it takes and the slag it leaves.</summary>
/// <param name="Joint">The joint.</param>
/// <param name="Seconds">How long the tool must be held on it.</param>
/// <param name="Slag">The slag the cut leaves, in kg, 0 for a clean one.</param>
/// <param name="Surge">What freeing a powered electronics part costs it, as a share of full condition.</param>
public sealed record SeverJob(
    JointId Joint,
    float Seconds,
    double Slag,
    double Surge = 0) : ToolJob(Seconds, Slag)
{
    /// <summary>
    /// The job for <paramref name="tool"/> on <paramref name="joint"/>, or null when that tool cannot undo that kind of
    /// joint. The driver and the precision cutter leave no slag; the lance does. The grapple undoes nothing. Every
    /// job carries the surge of <paramref name="tunables"/>.
    /// </summary>
    public static SeverJob? For(ToolSelection tool, Joint joint, ToolTunables tunables)
    {
        var (seconds, slag) = tool switch
        {
            { Tool: ToolKind.Driver } => (tunables.Driver.For(joint.Kind), 0),
            { Tool: ToolKind.Cutter, Mode: CutterMode.Precision } => (tunables.Cutter.Precision.For(joint.Kind), 0),
            { Tool: ToolKind.Cutter } => (tunables.Cutter.Lance.For(joint.Kind), tunables.Cutter.LanceSlag),
            _ => (null, 0),
        };
        return seconds is { } time ? new SeverJob(joint.Id, time, slag, tunables.Surge) : null;
    }

    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    public override Severance Perform(StructureGraph graph) =>
        Surging.After(Severing.Sever(graph, this.Joint, this.Slag), this.Surge);
}
