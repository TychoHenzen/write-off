using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>The check every new ship must pass before it reaches the bay.</summary>
internal static class ShipValidation
{
    /// <summary>The rules <paramref name="ship"/> breaks, empty when it keeps them all.</summary>
    /// <param name="ship">The ship to check.</param>
    /// <param name="tunables">The suit's width for the reach rule, and the band and prices for the value rule.</param>
    public static IReadOnlyList<ShipRule> BrokenRules(ShipDefinition ship, GeneratorTunables tunables) =>
        [.. Broken(ship, tunables)];

    private static IEnumerable<ShipRule> Broken(ShipDefinition ship, GeneratorTunables tunables)
    {
        if (PartsJoinedToKeel(ship) != ship.Parts.Count)
        {
            yield return ShipRule.Clamp;
        }

        if (SealedSpaces(ship, tunables.SuitWidth).Count > 0)
        {
            yield return ShipRule.Reach;
        }

        if (!tunables.Value.Admits(ship))
        {
            yield return ShipRule.Value;
        }
    }

    // ASSUMPTION: every part but a plate is a wall the cutter cannot open, and a plate is no wall at all, because the
    // cutter slices plates only. A doorway is a gap in those walls, so a room with one the suit fits through is not
    // sealed.
    /// <summary>The empty space of <paramref name="ship"/> that neither a door nor the cutter opens.</summary>
    internal static IReadOnlyList<Box> SealedSpaces(ShipDefinition ship, float suitWidth) =>
        SealedSpace.Within(ship.Parts.Where(part => part.Kind != PartKind.Plate), suitWidth);

    // ASSUMPTION: the keel is the clamp point. A frame ring or engine mount may hold the whole ship too, but the
    // generated ships name the keel as the part the jaws hold.
    /// <summary>How many parts of <paramref name="ship"/> joints connect to its keel, the keel included.</summary>
    internal static int PartsJoinedToKeel(ShipDefinition ship)
    {
        var reached = new HashSet<string>(StringComparer.Ordinal) { ship.Keel };
        var grew = true;
        while (grew)
        {
            var before = reached.Count;
            foreach (var joint in ship.Joints)
            {
                JoinIfOneEndReached(joint, reached);
            }

            grew = reached.Count > before;
        }

        return reached.Count;
    }

    private static void JoinIfOneEndReached(JointDefinition joint, HashSet<string> reached)
    {
        if (reached.Contains(joint.A))
        {
            reached.Add(joint.B);
        }

        if (reached.Contains(joint.B))
        {
            reached.Add(joint.A);
        }
    }
}
