using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>The check every new ship must pass before it reaches the bay.</summary>
internal static class ShipValidation
{
    /// <summary>The rules <paramref name="ship"/> breaks, empty when it keeps them all.</summary>
    public static IReadOnlyList<ShipRule> BrokenRules(ShipDefinition ship) =>
        KeelReachesEveryPart(ship) ? [] : [ShipRule.Clamp];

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
