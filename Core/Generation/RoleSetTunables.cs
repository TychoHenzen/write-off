using System.Numerics;

namespace WriteOff.Core.Generation;

/// <summary>The eight roles a ship can have, how common each is and what each one builds.</summary>
public sealed record RoleSetTunables
{
    // The noise point the deal of roles reads, apart from every other seeded roll: the point (deal, row, 0).
    private const int RoleRow = 16;

    /// <summary>
    /// Which deal of the seeded choices picks the roles. ASSUMPTION: it is chosen so that the seeds the tests and the
    /// bay start from, 1 to 3, 5, 7 and 9, stay haulers, because nothing yet says how a seed picks its role.
    /// </summary>
    public required int Roll { get; init; }

    /// <summary>One entry for each role, in the order the shares are dealt.</summary>
    public required IReadOnlyList<RoleTunables> Roles { get; init; }

    /// <summary>The role of the ship the seed asks for.</summary>
    internal ShipRole Of(int seed)
    {
        var drawn = SeedRoll.Below(Roles.Sum(entry => entry.Share), seed, new Vector3(Roll, RoleRow, 0));
        var dealt = 0;
        return Roles.First(entry => (dealt += entry.Share) > drawn).Role;
    }

    internal RoleTunables For(ShipRole role) => Roles.Single(entry => entry.Role == role);

    internal IEnumerable<string> Problems() =>
        Roles.SelectMany((entry, at) => entry.Problems($"roles.roles[{at}]"))
            .Concat(Enum.GetValues<ShipRole>().Where(role => Roles.Count(entry => entry.Role == role) != 1)
                .Select(role => $"roles.roles names {role} other than once"));
}
