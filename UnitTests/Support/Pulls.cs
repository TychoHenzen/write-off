using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>The grapple of <c>Data/grapple.json</c> pulling on a part of a ship, as the bay steps it.</summary>
internal static class Pulls
{
    public static GrappleTunables Tunables { get; } = DataFile.Load<GrappleTunables>("grapple.json");

    /// <summary>
    /// The ship after the grapple has pulled on <paramref name="part"/> for <paramref name="seconds"/>, in quarter
    /// second ticks, with each joint that tore out applied the way the bay does.
    /// </summary>
    public static StructureGraph On(StructureGraph ship, string part, float seconds)
    {
        var grapple = new Grapple(Tunables, ToolNumbers.Set.Surge);
        for (var held = 0f; held < seconds; held += 0.25f)
        {
            ship = grapple.Step(ship, Aimed(ship, part), 0.25f)?.Graph ?? ship;
        }

        return ship;
    }

    /// <summary>The ship after the driver has undone the first <paramref name="joints"/> joints of the part.</summary>
    public static StructureGraph Driven(StructureGraph ship, string part, int joints) =>
        ship.JointsOf(new PartId(part)).Take(joints)
            .Aggregate(ship, (graph, joint) => Severing.Sever(graph, joint.Id, 0).Graph);

    public static GrappleTarget Aimed(StructureGraph ship, string part) =>
        new(new PartId(part), ship.Part(new PartId(part)).Shape.Centroid, 3);
}
