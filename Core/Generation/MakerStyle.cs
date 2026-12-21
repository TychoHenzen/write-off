using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>
/// What a maker always builds the same way: its era, the metal of its frames and plates, where it puts a hauler's
/// breaker and valve, and what it writes on its ships.
/// </summary>
internal abstract record MakerStyle(ShipMaker Maker, ShipEra Era, Material Hull)
{
    /// <summary>
    /// The breakers and valves of a hauler with these modules along its spine and these pods beside them. A pod's
    /// position among the fittings follows the last module of the spine.
    /// </summary>
    public abstract IReadOnlyList<ShipFitting> Fittings(
        IReadOnlyList<ShipModule> modules, IReadOnlyList<SideModule> pods);

    /// <summary>What the maker stencils along a line where it runs through such a module, or empty.</summary>
    public abstract string Stencil(NetworkKind network, ModuleKind module);
}
