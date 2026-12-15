using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Ships;

/// <summary>
/// What cutting a joint sets off, read from the two parts the joint holds: the ones that still hold fuel, which ignite,
/// and the spaces still holding their air that they border, which blow out.
/// </summary>
public sealed record LiveCut
{
    // ASSUMPTION: only the fluid "fuel" ignites; the other fluids in Data/sorting.json do not.
    private static readonly Fluid Fuel = new("fuel");

    /// <summary>The parts of the joint that still hold fuel.</summary>
    public required IReadOnlyList<Part> Fuelled { get; init; }

    /// <summary>The spaces of the joint's parts that still hold their air, as boxes in the ship's frame.</summary>
    public required IReadOnlyList<Box> Spaces { get; init; }

    /// <summary>The fuel the joint's parts hold, in kg.</summary>
    public double FuelMass => Fuelled.Sum(part => part.Fluids.Where(IsFuel).Sum(entry => entry.Mass));

    /// <summary>Whether the cut would ignite a part or blow a room out.</summary>
    public bool IsLive => Fuelled.Count > 0 || Spaces.Count > 0;

    /// <summary>
    /// What the tool panel says of the cut before it is made, such as <c>Live: room holds air, holds 400 kg fuel</c>, or
    /// nothing when the cut is safe.
    /// </summary>
    public string Warning => IsLive ? $"Live: {string.Join(", ", Hazards())}" : string.Empty;

    /// <summary>What cutting <paramref name="joint"/> of <paramref name="graph"/> would set off.</summary>
    public static LiveCut Of(StructureGraph graph, Joint joint) => Of([graph.Part(joint.A), graph.Part(joint.B)]);

    /// <summary>What cutting a joint that holds the two parts <paramref name="held"/> would set off.</summary>
    public static LiveCut Of(IReadOnlyList<Part> held) => new()
    {
        Fuelled = [.. held.Where(part => part.Fluids.Any(IsFuel))],
        Spaces = [.. held.SelectMany(part => part.Pressurised).Distinct()],
    };

    /// <summary><paramref name="part"/> as it stands once the fire has burnt up its fuel and nothing else.</summary>
    internal static Part Burnt(Part part) => part with { Fluids = [.. part.Fluids.Where(entry => !IsFuel(entry))] };

    private static bool IsFuel(FluidMass entry) => entry.Fluid == Fuel;

    private IEnumerable<string> Hazards()
    {
        if (Spaces.Count > 0)
        {
            yield return "room holds air";
        }

        if (Fuelled.Count > 0)
        {
            yield return Wording.Invariant($"holds {FuelMass:0} kg fuel");
        }
    }
}
