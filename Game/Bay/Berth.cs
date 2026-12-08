using WriteOff.Core.Bay;
using WriteOff.Core.Generation;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Where the bay's ship docks. Each docking builds the ship and the beams that hold it, and gives the bay fresh tools,
/// tanks and drop points, so nothing of the ship before it lives on.
/// </summary>
public sealed class Berth
{
    private readonly BreakingBay _bay;
    private readonly BayLayout _layout;
    private readonly BeamTunables _beams = DataFiles.Load<BeamTunables>("beams.json");
    private readonly ToolTunables _tools = DataFiles.Load<ToolTunables>("tools.json");
    private readonly GrappleTunables _grapple = DataFiles.Load<GrappleTunables>("grapple.json");
    private int _nextSeed;

    public Berth(BreakingBay bay, BayLayout layout, Shipyard yard)
    {
        _bay = bay;
        _layout = layout;
        Yard = yard;
        _nextSeed = yard.Generator.Seed;
    }

    /// <summary>Where the berth's ships are built.</summary>
    public Shipyard Yard { get; }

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

    /// <summary>Docks the generated hauler of <paramref name="seed"/> in place of the ship in the bay.</summary>
    public void DockSeed(int seed)
    {
        _nextSeed = seed;
        DockNext();
    }

    /// <summary>Docks the generated hauler of the next seed in place of the ship in the bay.</summary>
    public void DockNext()
    {
        var hauler = ShipGenerator.Generate(_nextSeed, Yard.Generator);
        var readout = ShipInspection.Of(hauler, Yard.Generator).Readout;
        // ASSUMPTION: the title names the seed asked for, as the preview's card does, even when the ship was rebuilt
        // from a later seed.
        var title = hauler.Stats.TitleOfSeed(_nextSeed);
        var ship = GeneratedShipAssembly.Define(hauler, Yard.Generator) with { Name = title };
        Show(ship, Shipyard.GeneratorFile, readout);
        _nextSeed = hauler.Seed + 1;
    }

    private void Show(ShipDefinition ship, string source, string readout)
    {
        var graph = Yard.Assemble(ship, source);
        _bay.Ship.Build(graph, Yard.Overlay());
        _bay.Beams.Build(_beams, _layout.BeamSiteFor(graph));
        var tanks = new TankFarm();
        _bay.Player.Tools.Configure(new ToolHand(_tools, _grapple, tanks), Yard.Sorting.Grades, _bay.Ship);
        _bay.Drops.Build(Yard.Sorting, tanks, _bay.Ship);
        _bay.Hud.ShowShip(ship.Name, readout);
    }
}
