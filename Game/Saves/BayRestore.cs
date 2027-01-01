using System.Linq;
using WriteOff.Core.Saves;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Saves;

/// <summary>
/// Puts a saved bay back into a freshly built one: the wreck is built again from its seed, the record of changes is
/// made to it, and its pieces, its crushed parts and its tanks are set as they were.
/// </summary>
public static class BayRestore
{
    public static void Apply(BreakingBay bay, SavedBay saved)
    {
        var docking = Docking(bay, saved);
        var graph = saved.Changes.On(docking.Graph);
        // Keep the original docking graph for future save diffs, but only build the restored graph.
        bay.Berth.Arrive(docking, graph);
        PieceRestore.Apply(bay.Ship, saved);
        if (saved.Clamped.Count == 0)
        {
            bay.Berth.Clear(bay.Ship.Bodies.Free.All.ToList());
        }

        bay.Berth.NextSeed = saved.NextSeed;
        bay.Drops.Tanks.Pump(saved.Tanks);
        bay.Drops.Hopper.Stock.Add(saved.Shredded);
    }

    // The ship as it docked, before anything was done to it. Its readout keeps the value that hits in tow left.
    private static Docking Docking(BreakingBay bay, SavedBay saved)
    {
        var yard = bay.Berth.Yard;
        var made = saved.Ship.Seed is { } seed ? yard.Hauler(seed) : yard.HandBuilt(saved.Ship.File);
        var crush = new CrushedLook(bay.Ship.Art.Crushed, DataFiles.Load<TowTunables>("towing.json").CrushedThickness);
        FlatSaves.Give(crush, saved.Flattened);
        return made with { Readout = saved.Ship.Readout, Crush = crush };
    }
}
