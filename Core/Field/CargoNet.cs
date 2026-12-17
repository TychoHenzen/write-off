using WriteOff.Core.Readouts;
using WriteOff.Core.Sorting;
namespace WriteOff.Core.Field;
/// <summary>The shuttle's cargo net: it holds the parts cut off in the field until the shuttle is home.</summary>
public sealed class CargoNet(FieldTunables tunables)
{
    private readonly List<StripPart> _held = [];

    /// <summary>What the net holds now, in kg.</summary>
    public double Mass => _held.Sum(part => part.Mass);

    /// <summary>The parts in the net, in the order they were cut.</summary>
    public IReadOnlyList<StripPart> Held => _held;

    /// <summary>The net's say of what it holds against what it can hold.</summary>
    public string Readout => Wording.Invariant($"Net {Mass:#,0} of {tunables.NetCapacity:#,0} kg");

    /// <summary>What the sign on the net in the cockpit window says: how many parts it holds, and their mass.</summary>
    public string Sign => _held.Count == 0
        ? "Cargo net: empty"
        : Wording.Invariant($"Cargo net: {Wording.Counted(_held.Count, "part")}, {Mass:#,0} kg");

    /// <summary>Whether <paramref name="part"/> fits in what room the net has left.</summary>
    public bool Fits(StripPart part) => Mass + part.Mass <= tunables.NetCapacity;

    /// <summary>Puts <paramref name="part"/> in the net.</summary>
    /// <exception cref="InvalidOperationException">The part does not fit.</exception>
    public void Load(StripPart part)
    {
        if (!Fits(part))
        {
            throw new InvalidOperationException($"{part.Id} does not fit in the net");
        }
        _held.Add(part);
    }

    /// <summary>What to say once the net's <paramref name="lots"/> are unloaded in the bay.</summary>
    public static string Unloaded(IReadOnlyList<StockLot> lots)
    {
        var racked = lots.Count(lot => lot.Channel == ReportStock.Parts);
        var kilograms = lots.Sum(lot => lot.Kilograms);
        var racks = Wording.Counted(racked, "part");
        var plates = Wording.Counted(lots.Count - racked, "plate");
        return Wording.Invariant(
            $"Unloaded the net, {kilograms:#,0} kg: {racks} to the parts rack, {plates} to the bins");
    }

    /// <summary>Takes everything out of the net, as the stock it is, for the station to store.</summary>
    public IReadOnlyList<StockLot> Unload()
    {
        var lots = _held.Select(part => part.Lot).ToList();
        _held.Clear();
        return lots;
    }
}
