using System.Collections.Generic;
using WriteOff.Core.Generation;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tuning;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// Builds ships from the data files, whether they dock or only show on a card of the batch preview, so that a card and
/// the ship it docks are built by the same rules and drawn with the same art.
/// </summary>
public sealed class Shipyard
{
    public const string GeneratorFile = "generator.json";

    private readonly StructureTunables _structure = DataFiles.Load<StructureTunables>("structure.json");
    private readonly ShipArt _art;

    public Shipyard(GeneratorTunables generator, ShipArt art)
    {
        Generator = generator;
        _art = art;
    }

    public GeneratorTunables Generator { get; }

    public SortingRules Sorting { get; } = DataFiles.Load<SortingRules>("sorting.json");

    /// <summary>The batch of seeds the preview shows.</summary>
    public IReadOnlyList<BatchEntry> Batch() => ShipBatch.Of(Generator);

    /// <summary>The graph of <paramref name="ship"/>, which <paramref name="source"/> asked for.</summary>
    public StructureGraph Assemble(ShipDefinition ship, string source)
    {
        // A ship may only use the materials the sorting file lists, since each needs a bin.
        TuningJson.ThrowIfAny(Sorting.Unlisted(ship), source);
        return ShipAssembly.Assemble(ship, _structure, source);
    }

    /// <summary>The scanner's paint for each listed material.</summary>
    public MaterialOverlay Overlay() => new(Sorting.Catalog);

    /// <summary>How a ship's parts are drawn.</summary>
    public PartLooks Looks() => new(new PartPalette(_art), Overlay());
}
