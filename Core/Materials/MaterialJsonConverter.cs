using WriteOff.Core.Tuning;

namespace WriteOff.Core.Materials;

/// <summary>Reads a <see cref="Material"/> from its id string. <c>Data/sorting.json</c> lists the known ones.</summary>
public sealed class MaterialJsonConverter : IdJsonConverter<Material>
{
    public MaterialJsonConverter()
        : base("material", "ferrous")
    {
    }

    protected override Material Create(string id) => new(id);

    protected override string IdOf(Material value) => value.Id;
}
