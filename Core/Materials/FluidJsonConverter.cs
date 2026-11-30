using WriteOff.Core.Tuning;

namespace WriteOff.Core.Materials;

/// <summary>Reads a <see cref="Fluid"/> from its id string. <c>Data/sorting.json</c> lists the known ones.</summary>
public sealed class FluidJsonConverter : IdJsonConverter<Fluid>
{
    public FluidJsonConverter()
        : base("fluid", "fuel")
    {
    }

    protected override Fluid Create(string id) => new(id);

    protected override string IdOf(Fluid value) => value.Id;
}
