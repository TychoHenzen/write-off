using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// One piece of work for the tool in hand: how long the use key must be held, the slag the cut leaves in kg, and the
/// cut itself.
/// </summary>
public abstract record ToolJob(float Seconds, double Slag)
{
    /// <summary>Makes the cut on <paramref name="graph"/>, the ship as it stands now.</summary>
    public abstract ShipChange Perform(StructureGraph graph);
}
