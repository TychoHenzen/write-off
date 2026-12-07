using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>What one kilogram of a material is worth, in credits.</summary>
internal readonly record struct MaterialPrice(Material Material, double Price)
{
    public static MaterialPrice Of(Material material, double price) => new(material, price);
}
