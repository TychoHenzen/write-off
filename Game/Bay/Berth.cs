using System.Collections.Generic;
using WriteOff.Core.Bay;
using WriteOff.Core.Generation;
using WriteOff.Core.Grappling;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Core.Tuning;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Where the bay's ship docks. Each docking builds the ship and the beams that hold it, and gives the bay fresh tools,
/// tanks and drop points, so nothing of the ship before it lives on.
/// </summary>
public sealed class Berth
{
    private const string GeneratorFile = "generator.json";

    private readonly BreakingBay _bay;
    private readonly BayLayout _layout;
    private readonly GeneratorTunables _generator = DataFiles.Load<GeneratorTunables>(GeneratorFile);
    private readonly StructureTunables _structure = DataFiles.Load<StructureTunables>("structure.json");
    private readonly SortingRules _sorting = DataFiles.Load<SortingRules>("sorting.json");
    private readonly BeamTunables _beams = DataFiles.Load<BeamTunables>("beams.json");
    private readonly ToolTunables _tools = DataFiles.Load<ToolTunables>("tools.json");
    private readonly GrappleTunables _grapple = DataFiles.Load<GrappleTunables>("grapple.json");
    private int _nextSeed;

    public Berth(BreakingBay bay, BayLayout layout)
    {
        _bay = bay;
        _layout = layout;
        _nextSeed = _generator.Seed;
    }

    /// <summary>
    /// Docks the hand-built ship in <paramref name="file"/>, or with no file the hauler of the generator file's seed.
    /// </summary>
    public void Dock(string file)
    {
        // ASSUMPTION: the hauler after a hand-built ship is the one of the generator file's seed.
        if (file.Length > 0)
        {
            // The validation pass only checks generated ships, so a hand-built one has nothing to read out.
            Show(DataFiles.Load<ShipDefinition>(file), file, "");
            return;
        }

        DockNext();
    }

    /// <summary>The batch of seeds the preview shows, built by the same rules as the ships that dock.</summary>
    public IReadOnlyList<BatchEntry> Batch() => ShipBatch.Of(_generator);

    /// <summary>Docks the generated hauler of <paramref name="seed"/> in place of the ship in the bay.</summary>
    public void DockSeed(int seed)
    {
        _nextSeed = seed;
        DockNext();
    }

    /// <summary>Docks the generated hauler of the next seed in place of the ship in the bay.</summary>
    public void DockNext()
    {
        var hauler = ShipGenerator.Generate(_nextSeed, _generator);
        var readout = ShipInspection.Of(hauler, _generator).Readout;
        // ASSUMPTION: the title names the seed asked for, as the preview's card does, even when the ship was rebuilt
        // from a later seed.
        var title = hauler.Stats.TitleOfSeed(_nextSeed);
        Show(GeneratedShipAssembly.Define(hauler, _generator) with { Name = title }, GeneratorFile, readout);
        _nextSeed = hauler.Seed + 1;
    }

    private void Show(ShipDefinition ship, string source, string readout)
    {
        // A ship may only use the materials the sorting file lists, since each needs a bin.
        TuningJson.ThrowIfAny(_sorting.Unlisted(ship), source);
        var graph = ShipAssembly.Assemble(ship, _structure, source);
        _bay.Ship.Build(graph, new MaterialOverlay(_sorting.Catalog));
        _bay.Beams.Build(_beams, _layout.BeamSiteFor(graph));
        var tanks = new TankFarm();
        _bay.Player.Tools.Configure(new ToolHand(_tools, _grapple, tanks), _sorting.Grades, _bay.Ship);
        _bay.Drops.Build(_sorting, tanks, _bay.Ship);
        _bay.Hud.ShowShip(ship.Name, readout);
    }
}
