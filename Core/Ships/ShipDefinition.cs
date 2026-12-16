using WriteOff.Core.Geometry;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

/// <summary>
/// A hand-built ship file, such as <c>Data/hauler.json</c>. Loading checks that it can be assembled; assembly
/// (<see cref="ShipAssembly"/>) then checks what only the shapes show.
/// </summary>
public sealed record ShipDefinition : ITunables
{
    public required string Name { get; init; }

    /// <summary>The id of the part the jaws hold.</summary>
    public required string Keel { get; init; }

    public required IReadOnlyList<PartDefinition> Parts { get; init; }

    public required IReadOnlyList<JointDefinition> Joints { get; init; }

    /// <summary>
    /// The spaces the hull closes in, such as its rooms, as boxes in metres in the ship's frame out to the plates
    /// around them. Left out, it closes in none, so the years in the ring mark every face of a part they mark.
    /// </summary>
    public IReadOnlyList<Box> Indoors { get; init; } = [];

    /// <summary>
    /// The spaces of <see cref="Indoors"/> that still hold their air, as boxes in the same frame. Left out, none does.
    /// </summary>
    public IReadOnlyList<Box> Pressurised { get; init; } = [];

    /// <summary>The ship's mass in kg: the sum of its parts.</summary>
    // A method, because the loader takes a property's name as a key of the file and drops its value without a word.
    public double Mass() => Parts.Sum(part => part.Mass());

    public IEnumerable<string> Problems()
    {
        var ids = Parts.Select(part => part.Id).ToList();
        var known = ids.ToHashSet(StringComparer.Ordinal);
        var repeated = ids.GroupBy(id => id, StringComparer.Ordinal).Where(group => group.Count() > 1)
            .Select(group => $"part {group.Key} is defined more than once");
        var keel = known.Contains(Keel) ? [] : new[] { $"keel {Keel} is not a part" };
        return Parts.SelectMany(part => part.Problems())
            .Concat(repeated)
            .Concat(keel)
            .Concat((Indoors ?? []).SelectMany(Flat))
            .Concat(Joints.SelectMany((joint, number) => joint.Problems(number, known)));
    }

    private static IEnumerable<string> Flat(Box indoors, int number) =>
        TuningChecks.Positive($"indoors {number}.size", indoors.Size);
}
