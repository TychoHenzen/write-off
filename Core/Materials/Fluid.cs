using WriteOff.Core.Tuning;

namespace WriteOff.Core.Materials;

/// <summary>
/// A fluid a part can hold, such as <c>hydraulic_oil</c>, named the way the data files write it. The drain kit pumps
/// fluids into the tank farm, which keeps one tank for each fluid that <c>Data/sorting.json</c> lists.
/// </summary>
public readonly record struct Fluid(string Id)
{
    /// <summary>What a fluid id in a data file must look like.</summary>
    public static IdRule Ids { get; } = new IdRule("fluid", "fuel");

    /// <summary>The fluid in lower case words, for the interface: <c>hydraulic_oil</c> is hydraulic oil.</summary>
    // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
    public string Name => this.Id.Replace('_', ' ');

    public override string ToString() => this.Id;
}
