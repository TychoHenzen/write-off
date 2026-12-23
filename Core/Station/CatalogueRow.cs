namespace WriteOff.Core.Station;

/// <summary>What the Tender sells in one row of its catalogue: its name, its price, and when it runs.</summary>
/// <param name="Id">The name the save keeps the build by.</param>
/// <param name="Name">What the catalogue calls it.</param>
/// <param name="Price">What the Tender charges for it once, in credits.</param>
/// <param name="Runs">The words that say when it starts to run, for the notice of its building.</param>
internal readonly record struct CatalogueRow(string Id, string Name, double Price, string Runs)
{
    /// <summary>The row of a module.</summary>
    public static CatalogueRow Of(StationModule module) =>
        new(module.Id, module.Name, module.Price, "It runs from tomorrow");

    /// <summary>The row of the shredder.</summary>
    public static CatalogueRow Of(ShredderTunables shredder) =>
        new(ShredderTunables.Id, shredder.Name, shredder.Price, "It sorts its hopper tonight, while switched on");
}
