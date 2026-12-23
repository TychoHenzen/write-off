namespace WriteOff.Core.Station;

/// <summary>One row of the catalogue: the id the save keeps, the name, the price in credits, and when it runs.</summary>
internal readonly record struct CatalogueRow(string Id, string Name, double Price, string Runs)
{
    /// <summary>The row of a module.</summary>
    public static CatalogueRow Of(StationModule module) =>
        new(module.Id, module.Name, module.Price, "It runs from tomorrow");

    /// <summary>The row of the shredder.</summary>
    public static CatalogueRow Of(ShredderTunables shredder) =>
        new(ShredderTunables.Id, shredder.Name, shredder.Price, "It sorts its hopper tonight, while switched on");
}
