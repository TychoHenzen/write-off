using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Scanning;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The sorted stock in store, shown as objects where it is kept: a crate on the parts rack's pallet for each stored
/// part, and a slab in a bin or the chute for each lot of plates. They are only drawn, and they are made from the
/// station's stock alone, so no drop point's report counts them, the Tender sells the stock once, and they go when the
/// Tender buys it.
/// </summary>
public partial class StoredShelf : Node3D
{
    private IReadOnlyList<DropPoint> _points = [];
    private StoredObjects _objects = null!;
    private Stockroom? _shown;

    /// <summary>The station's stores, whose stock the shelf shows.</summary>
    [Export]
    public StationStores Stores { get; set; } = null!;

    /// <summary>The material of a stored part's crate.</summary>
    [Export]
    public Material Crate { get; set; } = null!;

    /// <summary>The material of a lot of plates, which a bin tints in its stream's colour.</summary>
    [Export]
    public Material Plate { get; set; } = null!;

    // ASSUMPTION: this node reads the sorting file itself, as DropPointModels does, so the drop points' art stays apart
    // from the code that runs their fields and reports.
    public override void _Ready()
    {
        var rules = DataFiles.Load<SortingRules>("sorting.json");
        _points = rules.DropPoints;
        _objects = new StoredObjects(Crate, Plate, new MaterialOverlay(rules.Catalog));
    }

    public override void _PhysicsProcess(double delta)
    {
        var stock = Stores.Today.Stock;
        if (ReferenceEquals(stock, _shown))
        {
            return;
        }

        _shown = stock;
        Nodes.Discard(GetChildren());
        foreach (var point in _points)
        {
            var lots = stock.Lots.Where(lot => lot.Channel == ReportStock.ChannelOf(point)).ToList();
            AddChildren(lots.Select((lot, index) => _objects.Of(point, lot, index)).OfType<MeshInstance3D>());
        }
    }

    private void AddChildren(IEnumerable<MeshInstance3D> objects)
    {
        foreach (var stored in objects)
        {
            AddChild(stored);
        }
    }
}
