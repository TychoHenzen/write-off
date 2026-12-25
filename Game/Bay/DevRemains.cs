using System.Linq;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// What the debug inputs of crew remains do, so a capture or a smoke check need not hunt a wreck for them: docking the
/// first hauler that carries remains, laying the remains in a drop point the way a player would carry them there, and
/// giving them a hard knock.
/// </summary>
public sealed class DevRemains(BreakingBay bay)
{
    // The energy of the knock, in joules, which costs the suit a few points of condition at the shipped knock file.
    private const double KnockJoules = 500;

    private const int SeedsSearched = 200;

    private readonly KnockTunables _knocks = DataFiles.Load<KnockTunables>("knocks.json");

    /// <summary>
    /// Docks the first generated hauler that carries crew remains a player could cut free, in place of the ship in the
    /// jaws. Remains clipped in a room that holds its air cannot be cut, so such a hauler is passed over.
    /// </summary>
    public void Dock()
    {
        var docking = Enumerable.Range(1, SeedsSearched).Select(seed => bay.Berth.Yard.Hauler(seed))
            .First(each => each.Graph.Parts.Any(part => CanLift(each.Graph, part)));
        bay.Berth.Arrive(docking);
    }

    /// <summary>
    /// Lays the remains in a drop point, as a player who carried them there would have: remains already cut free are
    /// carried on, and otherwise the first remains the cut allows are cut free. Remains the cut refuses stay clipped.
    /// </summary>
    public void Lay(DropKind at)
    {
        var graph = bay.Ship.Graph;
        var bench = new BankToBench(bay);
        if (graph.Parts.FirstOrDefault(part => Remains.Is(part) && IsFree(graph, part)) is { } free)
        {
            bench.Place(free.Id, at);
            return;
        }

        if (graph.Parts.FirstOrDefault(part => CanLift(graph, part)) is { } suit)
        {
            bench.Lay(part => part.Id == suit.Id, at);
        }
    }

    private static bool IsFree(StructureGraph graph, Part part) => graph.JointsOf(part.Id).Count == 0;

    private static bool CanLift(StructureGraph graph, Part part) =>
        Remains.Is(part) && PartCutter.Cuttable(graph, part);

    /// <summary>Gives the remains cut free, or else the first remains, one hard knock, as a hit would.</summary>
    public void Strike()
    {
        var graph = bay.Ship.Graph;
        var suit = graph.Parts.Where(Remains.Is).OrderBy(part => IsFree(graph, part) ? 0 : 1).First();
        if (Knocking.Hit(graph, [new Blow([suit.Id], KnockJoules)], _knocks) is { } knocked)
        {
            bay.Ship.Apply(knocked);
        }
    }
}
