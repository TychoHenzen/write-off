using System.Linq;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug input <c>dev_dock_worn_hauler</c> does: the hand-built hauler of <c>Data/hauler.json</c>, the ship
/// that has the wall panel panel-port-1a, docks in the jaws in place of the ship there, with its console bolted to
/// the deck at 90% condition. The file keeps the console at 80%, so a knock has points to take off it. A shot's
/// "press" list in the capture tool can send the input, because the capture tool cannot dock a hand-built ship itself.
/// </summary>
public sealed class DevHauler(BreakingBay bay)
{
    /// <summary>The ship file the input docks.</summary>
    public const string ShipFile = "hauler.json";

    /// <summary>The condition the console arrives with.</summary>
    public const double ConsoleCondition = 0.9;

    private static readonly PartId Console = new("console");

    /// <summary>Docks the hauler with its console at <see cref="ConsoleCondition"/>.</summary>
    public void Dock()
    {
        var docking = bay.Berth.Yard.HandBuilt(ShipFile);
        var graph = docking.Graph;
        var worn = graph.Parts.Select(part => part.Id == Console ? part with { Condition = ConsoleCondition } : part);
        bay.Berth.Arrive(docking with { Graph = new StructureGraph(graph.Keel, worn, graph.Joints) });
    }
}
