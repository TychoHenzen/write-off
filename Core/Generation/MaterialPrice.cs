using System.Text.Json.Serialization;
using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>What one kilogram of a material is worth.</summary>
public sealed record MaterialPrice
{
    /// <summary>The material's id, the way a data file writes it: <c>"material": "ferrous"</c>.</summary>
    [JsonPropertyName("material")]
    public required string MaterialId { get; init; }

    [JsonIgnore]
    public Material Material => new(this.MaterialId);

    /// <summary>The price of one kilogram, in credits.</summary>
    public required double Price { get; init; }

    public static MaterialPrice Of(Material material, double price) =>
        new MaterialPrice { MaterialId = material.Id, Price = price };
}
