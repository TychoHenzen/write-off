using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>
/// Who a ship's crew were, and which of them are still aboard in a sealed suit on their bunk, read from
/// <c>Data/generator.json</c>.
/// </summary>
public sealed record RemainsTunables
{
    // The rows of noise points the rolls read, apart from every other seeded roll: the point (member, row, 0).
    private const int RosterRow = 12;
    private const int AboardRow = 10;
    private const int TapeRow = 11;

    /// <summary>The names a crew roster is drawn from, which no ship uses twice.</summary>
    public required IReadOnlyList<string> Names { get; init; }

    /// <summary>
    /// The chance, from 0 to 1, that a crew member never left the ship. ASSUMPTION: about one in three, because the
    /// GDD says only that some wrecks still hold their crew.
    /// </summary>
    public required float Chance { get; init; }

    /// <summary>
    /// The chance, from 0 to 1, that a suit carries no name tape, so that nothing says who it is. ASSUMPTION: about
    /// one in four, so that most remains can be named and a few cannot.
    /// </summary>
    public required float BareChance { get; init; }

    /// <summary>The suit's full size along each axis, in metres.</summary>
    public required Vector3 Size { get; init; }

    public required IReadOnlyList<MaterialMass> Materials { get; init; }

    /// <summary>The names of the <paramref name="crew"/> of the ship built from <paramref name="seed"/>.</summary>
    internal IReadOnlyList<string> RosterOf(int seed, int crew)
    {
        var first = SeedRoll.Below(Names.Count, seed, new Vector3(0, RosterRow, 0));
        return [.. Enumerable.Range(0, crew).Select(member => Names[(first + member) % Names.Count])];
    }

    /// <summary>Whether crew member <paramref name="member"/>, counted from 1, never left the ship.</summary>
    internal bool IsAboard(int seed, int member) => Rolls(seed, member, AboardRow) < Chance;

    /// <summary>Whether crew member <paramref name="member"/>'s suit carries a name tape.</summary>
    internal bool IsTaped(int seed, int member) => Rolls(seed, member, TapeRow) >= BareChance;

    internal IEnumerable<string> Problems(int mostCrew) =>
        TuningChecks.Positive("remains.size", Size)
            .Concat(Names.Count < mostCrew ? [$"remains.names must list at least {mostCrew} names"] : [])
            .Concat(Names.Distinct().Count() < Names.Count ? ["remains.names lists a name twice"] : [])
            .Concat(Chance is < 0 or > 1 ? ["remains.chance must be from 0 to 1"] : [])
            .Concat(BareChance is < 0 or > 1 ? ["remains.bare_chance must be from 0 to 1"] : [])
            .Concat(MaterialChecks.Of("remains.materials", Materials));

    private static float Rolls(int seed, int member, int row) =>
        (ValueNoise.At(new Vector3(member, row, 0), seed) + 1) / 2;
}
