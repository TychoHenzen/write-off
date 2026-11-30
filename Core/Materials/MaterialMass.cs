using System.Text.Json.Serialization;

namespace WriteOff.Core.Materials;

/// <summary>How much of one material a part holds.</summary>
public sealed record MaterialMass
{
    /// <summary>The material's id, the way a data file writes it: <c>"material": "ferrous"</c>.</summary>
    [JsonPropertyName("material")]
    public required string MaterialId { get; init; }

    [JsonIgnore]
    public Material Material => new(this.MaterialId);

    /// <summary>The mass, in kilograms.</summary>
    public required double Mass { get; init; }

    public static MaterialMass Of(Material material, double mass) =>
        new MaterialMass { MaterialId = material.Id, Mass = mass };
}
