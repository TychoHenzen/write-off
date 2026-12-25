using System.Numerics;
using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Ships;

/// <summary>One part as a ship file writes it: an axis-aligned box and what it is made of.</summary>
public sealed record PartDefinition
{
    public required string Id { get; init; }

    public required PartKind Kind { get; init; }

    /// <summary>The box's center, in metres in the ship's frame.</summary>
    public required Vector3 Center { get; init; }

    /// <summary>
    /// The box's full size along each axis, in metres. Neighbouring boxes touch; assembly opens the gaps.
    /// </summary>
    public required Vector3 Size { get; init; }

    public required IReadOnlyList<MaterialMass> Materials { get; init; }

    /// <summary>The fluids the part holds, which only a component may. Left out, it holds none.</summary>
    public IReadOnlyList<FluidMass> Fluids { get; init; } = [];

    /// <summary>
    /// The name of how the part is drawn, such as <c>pipe-fuel</c>. Left out, its id and materials decide.
    /// </summary>
    public string Look { get; init; } = "";

    /// <summary>Which way the front of the part's model looks. Left out, it looks into the room.</summary>
    public PartFront? Front { get; init; }

    /// <summary>The look a slice of the part wears. Left out, a slice keeps the part's look.</summary>
    public string SliceLook { get; init; } = "";

    /// <summary>What the ship's past left on the part. Left out, it carries nothing.</summary>
    public IReadOnlyList<PartMark> Marks { get; init; } = [];

    /// <summary>The words painted on the part. Left out, it carries none.</summary>
    public IReadOnlyList<PartSign> Signs { get; init; } = [];

    /// <summary>What the relay's public registry says about the part's serial. Left out, it has none.</summary>
    public string Registry { get; init; } = "";

    /// <summary>The ids of the story fragments the part shows, such as a terminal's screen. Left out, none.</summary>
    public IReadOnlyList<string> Papers { get; init; } = [];

    /// <summary>
    /// The items a player finds by looking at the part up close, each as it reads, such as a log on a terminal's
    /// screen or a photo's caption. Left out, there is nothing to find.
    /// </summary>
    public IReadOnlyList<string> Evidence { get; init; } = [];

    /// <summary>The names on the ship's crew roster, for a crew member's remains. Left out, it has none.</summary>
    public IReadOnlyList<string> Roster { get; init; } = [];

    /// <summary>
    /// The plate's own shape when it is not a box. <see cref="Center"/> and <see cref="Size"/> then hold its bounds.
    /// Left out, the part is the box.
    /// </summary>
    public SlabShape? Slab { get; init; }

    /// <summary>
    /// How much of its worth the part kept, above 0 and up to 1: 0.8 is 80% condition. Left out, the part is as new.
    /// </summary>
    public double? Condition { get; init; }

    /// <summary>The part's mass in kg: its materials and fluids.</summary>
    // A method, because the loader takes a property's name as a key of the file and drops its value without a word.
    public double Mass() => Materials.Sum(entry => entry.Mass) + Fluids.Sum(entry => entry.Mass);

    internal IEnumerable<string> Problems()
    {
        var materials = Materials ?? [];
        var fluids = Fluids ?? [];
        var empty = materials.Count == 0 ? [$"{Id} has no materials"] : Array.Empty<string>();
        var held = fluids.Count > 0 && Kind != PartKind.Component
            ? [$"{Id} holds fluid, but only a component can"]
            : Array.Empty<string>();
        return TuningChecks.Positive($"{Id}.size", Size)
            .Concat(empty)
            .Concat(materials.SelectMany(entry => TuningChecks.Positive($"{Id}.{entry.MaterialId}", entry.Mass)))
            .Concat(TuningChecks.Repeated(Id, materials.Select(entry => entry.MaterialId)))
            .Concat(Material.Ids.Blank($"{Id}.materials", materials.Select(entry => entry.MaterialId)))
            .Concat(held)
            .Concat(fluids.SelectMany(entry => TuningChecks.Positive($"{Id}.{entry.FluidId}", entry.Mass)))
            .Concat(TuningChecks.Repeated(Id, fluids.Select(entry => entry.FluidId)))
            .Concat(Fluid.Ids.Blank($"{Id}.fluids", fluids.Select(entry => entry.FluidId)))
            .Concat(Slab?.Problems(Id) ?? [])
            .Concat(Kept());
    }

    private IEnumerable<string> Kept() =>
        Condition is { } kept && !(kept is > 0 and <= 1)
            ? [FormattableString.Invariant($"{Id}.condition must be above 0 and at most 1, was {kept}")]
            : [];
}
