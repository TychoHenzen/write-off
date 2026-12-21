using System.Linq;
using WriteOff.Core.Ships;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug input <c>dev_pump_arrival_condition</c> does for example E12: the hauler arrives with the pump at 80%
/// condition, as the example says. The ship of seed 1 wears its pump at 87%, so the panel would read 405 credits before
/// the pull and 209 credits at 47% after it, where the example reads 372 credits at 80% and then 178 credits at 40%.
/// The condition changes through a <see cref="Knocked"/> change, so the pump stays bolted where it stands.
/// </summary>
public sealed class PumpArrival(ShipView ship)
{
    // Example E12 has the hauler arrive with the pump at 80% condition.
    private const double ArrivalCondition = 0.8;

    // ASSUMPTION: the capture tool docks the generated hauler of seed 1. Its pump is the one in the reactor room that
    // the E12 shots aim at, held by two bolts.
    public static readonly PartId Pump = new("reactor4-pump-2");

    /// <summary>Sets the pump to its arrival condition, unless a tear has already marked it.</summary>
    public void Arrive()
    {
        if (!ship.Shown || !ship.Graph.Has(Pump) || ship.Graph.Part(Pump).TearDamage > 0)
        {
            return;
        }

        var graph = ship.Graph;
        var worn = graph.Parts.Select(part => part.Id == Pump ? part with { Condition = ArrivalCondition } : part);
        ship.Apply(new Knocked(new StructureGraph(graph.Keel, worn, graph.Joints), [Pump]));
    }
}
