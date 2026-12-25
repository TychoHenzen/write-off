using WriteOff.Core.Generation.Hull;
using WriteOff.Core.Ships;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// Turns a generated ship into the parts and joints of a ship file, so that <see cref="ShipAssembly"/> builds it and
/// the bay breaks it as it does any ship.
/// </summary>
public static class GeneratedShipAssembly
{
    /// <summary>
    /// The ship's parts and joints, named by its nameplate: a keel under a row of rooms, one to a module, and the pods
    /// clamped beside them, with their plating, walls and airlocks, its cables and pipes, its fittings and what stands
    /// in each room.
    /// </summary>
    /// <exception cref="InvalidDataException">The tunables cannot be built into a ship.</exception>
    public static ShipDefinition Define(GeneratedShip ship, GeneratorTunables tunables)
    {
        var plan = HullPlan.Of(ship, tunables);
        var draft = new ShipDraft(tunables.BoltInset);
        Frames.Add(draft, plan);
        Plating.Add(draft, plan);
        Walls.Add(draft, plan);
        Airlocks.Add(draft, plan);
        ModuleSurfaces.Add(draft, plan);
        foreach (var line in ship.Lines)
        {
            Pipes.Add(draft, plan, line);
            Cables.Add(draft, plan, line);
        }

        Fit(draft, plan, ship);

        // The skin goes on last, because its slabs' boxes would crowd the furniture out of its rooms.
        HullSkin.Add(draft, plan);
        var marked = RingTime.Mark(Scorching.Mark(draft.ToDefinition(ship.Stats.Nameplate), plan, ship.History), plan);
        var worn = Conditioning.Mark(Records.Post(marked, plan, ship), tunables.PartCondition, ship.Seed);
        var definition = worn with { Pressurised = RoomSpaces.Pressurised(plan, ship.Condition.Rooms) };
        TuningJson.ThrowIfAny(definition.Problems(), definition.Name);
        return definition;
    }

    // The pods' feeds join the lines of the spine, and their fittings stand on the feeds.
    private static void Fit(ShipDraft draft, HullPlan plan, GeneratedShip ship)
    {
        PodMounts.Add(draft, plan);
        FittingMounts.Add(draft, plan, ship.Fittings);
        Furnishing.Add(draft, plan);
        JunctionBoxes.Add(draft, plan);
        SerialPlates.Add(draft, plan, ship);
        CrewRemains.Add(draft, plan, ship);
    }
}
