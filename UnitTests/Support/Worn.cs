using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Ships whose parts are at a chosen condition, for tests that start from a state the data files lack.</summary>
internal static class Worn
{
    /// <summary>The knock tunables as shipped.</summary>
    public static KnockTunables Knocks { get; } = DataFile.Load<KnockTunables>("knocks.json");

    /// <summary><paramref name="ship"/> with <paramref name="part"/> at <paramref name="condition"/>.</summary>
    public static StructureGraph At(StructureGraph ship, string part, double condition)
    {
        var parts = ship.Parts.Select(each => each.Id.Value == part ? each with { Condition = condition } : each);
        return new StructureGraph(ship.Keel, parts, ship.Joints);
    }

    /// <summary>A blow of <paramref name="energy"/> joules between the parts named by <paramref name="ids"/>.</summary>
    public static Blow Hit(double energy, params string[] ids) => new([.. ids.Select(id => new PartId(id))], energy);
}
