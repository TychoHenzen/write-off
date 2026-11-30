using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>One part for the drain kit to empty, and how long the pump takes. Draining leaves no slag.</summary>
/// <param name="Part">The part.</param>
/// <param name="Seconds">How long the drain kit must be held on it.</param>
public sealed record DrainJob(PartId Part, float Seconds) : ToolJob(Seconds, 0)
{
    /// <summary>The job of draining <paramref name="part"/>, or null when it holds no fluid.</summary>
    public static DrainJob? For(Part part, DrainTunables tunables)
    {
        var mass = part.Fluids.Sum(entry => entry.Mass);
        return mass > 0 ? new DrainJob(part.Id, tunables.Hookup + (float)(mass / tunables.Rate)) : null;
    }

    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    public override Drained Perform(StructureGraph graph) => Draining.Drain(graph, this.Part);
}
