using System.Text.Json.Serialization;

namespace WriteOff.Core.Materials;

/// <summary>How much of one fluid a part holds.</summary>
public sealed record FluidMass
{
    /// <summary>The fluid's id, the way a data file writes it: <c>"fluid": "fuel"</c>.</summary>
    [JsonPropertyName("fluid")]
    public required string FluidId { get; init; }

    [JsonIgnore]
    public Fluid Fluid => new(this.FluidId);

    /// <summary>The mass, in kilograms.</summary>
    public required double Mass { get; init; }

    public static FluidMass Of(Fluid fluid, double mass) => new FluidMass { FluidId = fluid.Id, Mass = mass };
}
