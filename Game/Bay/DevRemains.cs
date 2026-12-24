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

    /// <summary>Docks the first generated hauler that carries crew remains, in place of the ship in the jaws.</summary>
    public void Dock()
    {
        var docking = Enumerable.Range(1, SeedsSearched).Select(seed => bay.Berth.Yard.Hauler(seed))
            .First(each => each.Graph.Parts.Any(Remains.Is));
        bay.Berth.Arrive(docking);
    }

    /// <summary>Cuts the first remains of the wreck free, unless they are, and lays them in a drop point.</summary>
    public void Lay(DropKind at)
    {
        var suit = bay.Ship.Graph.Parts.FirstOrDefault(Remains.Is);
        if (suit is null || !bay.Ship.Shown)
        {
            return;
        }

        var bench = new BankToBench(bay);
        bench.Lay(part => part.Id == suit.Id, at);
        bench.Place(suit.Id, at);
    }

    /// <summary>Gives the first remains of the wreck one hard knock, as a hit at speed would.</summary>
    public void Strike()
    {
        var suit = bay.Ship.Graph.Parts.First(Remains.Is);
        if (Knocking.Hit(bay.Ship.Graph, [new Blow([suit.Id], KnockJoules)], _knocks) is { } knocked)
        {
            bay.Ship.Apply(knocked);
        }
    }
}
