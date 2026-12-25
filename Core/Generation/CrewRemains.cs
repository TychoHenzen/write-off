using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Lays each crew member who never left the ship in a sealed suit on their own bunk, clipped down, with the name from
/// the crew roster on a tape on the suit's chest unless the crew member left none. The suit is as new, because no
/// ship's years wear it.
/// </summary>
internal static class CrewRemains
{
    /// <summary>What a remains part's id ends with, after the id of the bunk it lies on.</summary>
    public const string IdEnd = "-remains";

    // ASSUMPTION: the n-th bunk in the order the kits stand them is the n-th crew member's, because a bunk keeps no
    // owner, and the kits list the bunks in crew order.
    public static void Add(ShipDraft draft, HullPlan plan, GeneratedShip ship)
    {
        var tunables = plan.Tunables.Remains;
        var bunks = draft.Parts.Where(part => part.Look == "bunk").ToList();
        for (var at = 0; at < Math.Min(bunks.Count, ship.Roster.Count); at++)
        {
            if (tunables.IsAboard(ship.Seed, at + 1))
            {
                var tape = tunables.IsTaped(ship.Seed, at + 1) ? ship.Roster[at] : null;
                Lay(draft, tunables, new Laying(bunks[at], tape, ship.Roster));
            }
        }
    }

    private static void Lay(ShipDraft draft, RemainsTunables tunables, Laying laying)
    {
        var size = Along(tunables.Size, laying.Bunk.Size);
        var id = laying.Bunk.Id + IdEnd;
        var center = laying.Bunk.Center + new Vector3(0, (laying.Bunk.Size.Y + size.Y) / 2, 0);
        draft.Add(Stock.Part(PartKind.Component, id, new Box(center, size)) with
        {
            Materials = tunables.Materials,
            Look = Remains.Look,
            Condition = 1,
            Signs = Tape(laying.Tape, center + new Vector3(0, size.Y, 0)),
            Roster = laying.Roster,
        });
        draft.Join(JointKind.Clip, id, laying.Bunk.Id);
    }

    // The suit lies along the bunk's longer side, as a bunk the kit stands across the room asks.
    private static Vector3 Along(Vector3 size, Vector3 bunk) =>
        bunk.X > bunk.Z ? new Vector3(size.Z, size.Y, size.X) : size;

    private static IReadOnlyList<PartSign> Tape(string? name, Vector3 at) =>
        name is null ? [] : [new PartSign(name, at, SignFacing.Tag)];

    /// <summary>One suit to lay: its bunk, the name on its tape if it has one, and the crew roster.</summary>
    private readonly record struct Laying(PartDefinition Bunk, string? Tape, IReadOnlyList<string> Roster);
}
