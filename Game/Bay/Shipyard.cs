using System.Collections.Generic;
using WriteOff.Core.Feedback;
using WriteOff.Core.Generation;
using WriteOff.Core.Materials;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Sorting;
using WriteOff.Core.Story;
using WriteOff.Core.Tools;
using WriteOff.Core.Tuning;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;
using WriteOff.Game.Story;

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
    private System.Lazy<StoryWorld> _world;

    public Shipyard(GeneratorTunables generator, ShipArt art)
    {
        Generator = generator;
        _art = art;
        _world = new System.Lazy<StoryWorld>(() => StoryShelf.WorldOf(generator));
    }

    public GeneratorTunables Generator { get; }

    /// <summary>The story of the game's world, which says which wreck holds which fragment.</summary>
    public StoryWorld World => _world.Value;

    /// <summary>Builds the story again as a new game of <paramref name="worldSeed"/> would, for later ships.</summary>
    public void Reseed(int worldSeed) =>
        _world = new System.Lazy<StoryWorld>(() => StoryShelf.WorldOf(Generator, worldSeed));

    public SortingRules Sorting { get; } = DataFiles.Load<SortingRules>("sorting.json");

    private PriceList Prices { get; } = DataFiles.Load<PriceList>("prices.json");

    /// <summary>The batch of seeds the preview shows, or the ships of <paramref name="role"/> when given.</summary>
    public IReadOnlyList<BatchEntry> Batch(ShipRole? role) =>
        role is { } only ? ShipBatch.Of(Generator, only) : ShipBatch.Of(Generator);

    /// <summary>The graph of <paramref name="ship"/>, which <paramref name="source"/> asked for.</summary>
    public StructureGraph Assemble(ShipDefinition ship, string source)
    {
        // A ship may only use the materials the sorting file lists, since each needs a bin.
        TuningJson.ThrowIfAny(Sorting.Unlisted(ship), source);
        return ShipAssembly.Assemble(ship, _structure, source);
    }

    /// <summary>The hand-built ship in <paramref name="file"/>, ready to dock.</summary>
    public Docking HandBuilt(string file)
    {
        var ship = DataFiles.Load<ShipDefinition>(file);
        // The validation pass only checks generated ships, so a hand-built one has nothing to read out.
        var named = new DockedShip { Name = ship.Name };
        var graph = Assemble(ship, file);
        return new Docking { Seed = 0, Ship = ship, File = file, Named = named, Readout = "", Graph = graph };
    }

    /// <summary>
    /// The generated hauler of <paramref name="seed"/>, ready to dock. The <paramref name="damage"/> of a wreck in tow
    /// sets the value its readout gives, for the parts that collisions crushed are worth less.
    /// </summary>
    public Docking Hauler(int seed, WreckDamage? damage = null)
    {
        var hauler = ShipGenerator.Generate(seed, Generator) with { Notes = World.NotesOf(seed) };
        // ASSUMPTION: the title names the seed asked for, as the preview's card does, even when the ship was rebuilt
        // from a later seed.
        var ship = GeneratedShipAssembly.Define(hauler, Generator) with { Name = hauler.Stats.TitleOfSeed(seed) };
        var inspection = ShipInspection.Of(hauler, Generator);
        var readout = (damage is null ? inspection : inspection with { Value = damage.Value }).Readout;
        var graph = Assemble(ship, GeneratorFile);
        // ASSUMPTION: a report names the seed the title does, so a reader finds the ship under the HUD's number.
        var named = new DockedShip { Name = hauler.Stats.Nameplate, Seed = seed };
        return new Docking { Seed = hauler.Seed, Ship = ship, Named = named, Readout = readout, Graph = graph };
    }

    /// <summary>What the tool panel reads besides the tool hand: the grades, and what a part is worth.</summary>
    public PanelTerms ReadoutTerms() => new(Sorting.Grades, new PartValues(Sorting.PartsRack, Prices));

    /// <summary>The scanner's paint for each listed material.</summary>
    public MaterialOverlay Overlay() => new(Sorting.Catalog);

    /// <summary>How a ship's parts are drawn.</summary>
    public PartLooks Looks() => new(new PartPalette(_art), Overlay());
}
