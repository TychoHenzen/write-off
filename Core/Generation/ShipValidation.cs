using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>The check every new ship must pass before it reaches the bay.</summary>
internal static class ShipValidation
{
    /// <summary>The rules <paramref name="ship"/> breaks, empty when it keeps them all.</summary>
    /// <param name="ship">The ship to check.</param>
    /// <param name="value">The band and prices the value rule uses. Left out, the value rule is not checked.</param>
    public static IReadOnlyList<ShipRule> BrokenRules(ShipDefinition ship, ValueTunables? value = null) =>
        [.. Broken(ship, value)];

    private static IEnumerable<ShipRule> Broken(ShipDefinition ship, ValueTunables? value)
    {
        if (!KeelReachesEveryPart(ship))
        {
            yield return ShipRule.Clamp;
        }

        if (HasRoomTheCutterCannotOpen(ship))
        {
            yield return ShipRule.Reach;
        }

        if (value is not null && IsOutsideBand(ship, value))
        {
            yield return ShipRule.Value;
        }
    }

    // ASSUMPTION: a material with no listed price is worth nothing, so a ship made of it only lowers the total.
    private static bool IsOutsideBand(ShipDefinition ship, ValueTunables value)
    {
        var worth = ship.Parts.SelectMany(part => part.Materials).Sum(mass => mass.Mass * PriceOf(mass, value));
        return Math.Clamp(worth, value.MinValue, value.MaxValue) != worth;
    }

    private static double PriceOf(MaterialMass mass, ValueTunables value) =>
        value.Prices.Where(price => price.Material == mass.Material).Sum(price => price.Price);

    // ASSUMPTION: every part but a plate is a wall the cutter cannot open, and a plate is no wall at all, because the
    // cutter slices plates only. A doorway is a gap in those walls, so a room with one is not sealed.
    private static bool HasRoomTheCutterCannotOpen(ShipDefinition ship) =>
        SealedSpace.Exists(ship.Parts.Where(part => part.Kind != PartKind.Plate));

    // ASSUMPTION: the keel is the clamp point. A frame ring or engine mount may hold the whole ship too, but the
    // generated ships name the keel as the part the jaws hold.
    private static bool KeelReachesEveryPart(ShipDefinition ship)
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

        return reached.Count == ship.Parts.Count;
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
