using System.Text.Json.Serialization;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Ships;

/// <summary>One node of the structure graph: a frame, plate or component with its shape and materials.</summary>
public sealed record Part
{
    public required PartId Id { get; init; }

    public required PartKind Kind { get; init; }

    /// <summary>The part's shape in the ship's frame.</summary>
    public required Prism Shape { get; init; }

    /// <summary>What the part is made of. A compound part, such as a wall panel, lists several materials.</summary>
    public required IReadOnlyList<MaterialMass> Composition { get; init; }

    /// <summary>Slag the lance left on the part, in kg. It adds mass and lowers every material's purity.</summary>
    public double Slag { get; init; }

    [JsonIgnore]
    public PartCondition State { get; init; } = new();

    public double Condition { get => State.Condition; init => State = State.SetCondition(value); }

    public double TearDamage { get => State.TearDamage; init => State = State.SetTearDamage(value); }

    /// <summary>The fluids the part holds until the drain kit empties it. Only a component holds any.</summary>
    public IReadOnlyList<FluidMass> Fluids { get; init; } = [];

    /// <summary>The name of how the part is drawn, or empty when its id and materials decide.</summary>
    public string Look { get; init; } = "";

    /// <summary>Which way the front of the part's model looks, if it has one. A model with none ignores it.</summary>
    public PartFront Front { get; init; }

    /// <summary>
    /// <summary>A slice's look; empty keeps <see cref="Look"/>. A whole-part look names its pieces' fallback.</summary>
    public string SliceLook { get; init; } = "";

    /// <summary>What the ship's past left on the part. A slice keeps the marks of the plate it came from.</summary>
    public IReadOnlyList<PartMark> Marks { get; init; } = [];

    /// <summary>
    /// <summary>Hull spaces this part borders in ship frame, as boxes. Slices keep them; <see cref="Weathering"/> uses
    /// them to find where the part faces space.</summary>
    public IReadOnlyList<Box> Indoors { get; init; } = [];

    /// <summary>The spaces the part borders that still hold their air, as boxes in the ship's frame.</summary>
    public IReadOnlyList<Box> Pressurised { get; init; } = [];

    /// <summary>The words painted on the part. A plate carries none, so a slice never has to share them out.</summary>
    public IReadOnlyList<PartSign> Signs { get; init; } = [];

    /// <summary>What the relay's public registry says about the serial the part carries, or empty if none.</summary>
    public string Registry { get; init; } = "";

    /// <summary>The ids of the story fragments the part shows, read as the crosshair rests there.</summary>
    public IReadOnlyList<string> Papers { get; init; } = [];

    /// <summary>The items a player finds by looking at the part up close. A slice holds none.</summary>
    public IReadOnlyList<string> Evidence { get; init; } = [];

    /// <summary>The names on the crew roster of the ship the part came from.</summary>
    public IReadOnlyList<string> Roster { get; init; } = [];

    public PartId? StrippedFrom { get => State.StrippedFrom; init => State = State.SetSource(value); }

    public bool Powered { get => State.Powered; init => State = State with { Powered = value }; }

    public bool Opened { get => State.Opened; init => State = State with { Opened = value }; }

    /// <summary>The part's name on signs: its id, or what a bench component holds now and where it came from.</summary>
    public string Name => StrippedFrom is { } source
        ? Wording.Invariant($"{Composition[0].Mass:0.#} kg {Composition[0].Material.Name} from {source}")
        : Id.Value;

    /// <summary>Mass in kg that belongs to no material stream: the slag, and any fluid not yet drained.</summary>
    public double Contamination => Slag + Fluids.Sum(entry => entry.Mass);

    /// <summary>The part's mass in kg: its materials, slag and fluids.</summary>
    public double Mass => Composition.Sum(entry => entry.Mass) + Contamination;
}
