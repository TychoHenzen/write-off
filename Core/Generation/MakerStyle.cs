using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>
/// What a maker always builds the same way: its era, the metal of its frames and plates, where it puts a hauler's
/// breaker and valve, and what it writes on its ships.
/// </summary>
internal abstract record MakerStyle(ShipMaker Maker, ShipEra Era, Material Hull)
{
    /// <summary>
    /// The breakers and valves of a ship with these modules along its spine and these pods beside them. A pod's
    /// position among the fittings follows the last module of the spine.
    /// </summary>
    public abstract IReadOnlyList<ShipFitting> Fittings(
        IReadOnlyList<ShipModule> modules, IReadOnlyList<SideModule> pods);

    /// <summary>What the maker stencils along a line where it runs through such a module, or empty.</summary>
    public abstract string Stencil(NetworkKind network, ModuleKind module);

    /// <summary>Whether the maker hides each room's junction box behind ceiling trim.</summary>
    public virtual bool HidesJunctions => false;

    /// <summary>The modules as the maker leaves the ship: the same list, unless the maker refits its ships.</summary>
    public virtual IReadOnlyList<ShipModule> Refitted(IReadOnlyList<ShipModule> modules, int seed) => modules;

    /// <summary>One breaker and one valve inside the reactor room, away from every joint.</summary>
    protected static ShipFitting[] InReactor(IReadOnlyList<ShipModule> modules)
    {
        var reactor = Enumerable.Range(0, modules.Count).Single(at => modules[at].Kind == ModuleKind.Reactor);
        return [new(FittingKind.Breaker, reactor, reactor), new(FittingKind.Valve, reactor, reactor)];
    }
}
