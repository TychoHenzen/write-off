using System.Numerics;
using System.Text.Json.Serialization;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Sorting;

/// <summary>A box in the bay where pieces are dropped off, read from <c>Data/sorting.json</c>.</summary>
public sealed record DropPoint
{
    public required string Id { get; init; }

    public required DropKind Kind { get; init; }

    /// <summary>The id of the stream a bin takes, such as <c>ferrous</c>. Only a bin names one.</summary>
    [JsonPropertyName("material")]
    public string? MaterialId { get; init; }

    /// <summary>The box's centre, in metres in the bay's frame.</summary>
    public required Vector3 Center { get; init; }

    /// <summary>The box's full size along each axis, in metres.</summary>
    public required Vector3 Size { get; init; }

    /// <summary>The stream a bin takes.</summary>
    [JsonIgnore]
    public Material Material => new(this.MaterialId ?? string.Empty);

    [JsonIgnore]
    public Box Box => new(Center, Size);

    /// <summary>The name its readout shows, such as Ferrous bin or Parts rack.</summary>
    [JsonIgnore]
    public string Title => Wording.Capitalised(Kind == DropKind.Bin ? $"{Material.Name} bin" : Wording.Words(Kind));

    internal IEnumerable<string> Problems()
    {
        var bin = Kind == DropKind.Bin;
        string[] naming = bin == (MaterialId is not null) ? []
            : bin ? [$"{Id} is a bin, so it must name a material"]
            : [$"{Id} is not a bin, so it must not name a material"];
        return TuningChecks.Positive($"{Id}.size", Size)
            .Concat(naming)
            .Concat(Material.Ids.Blank($"{Id}.material", MaterialId is null ? [] : [MaterialId]));
    }
}
