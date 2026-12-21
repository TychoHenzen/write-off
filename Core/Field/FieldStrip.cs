using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;
namespace WriteOff.Core.Field;
/// <summary>
/// The valuable parts left on one wreck that is too big to tow, and the cut in hand. Holding the strip control cuts
/// the most valuable part that fits the net, and letting go of it drops a cut half made.
/// </summary>
public sealed class FieldStrip
{
    private readonly FieldTunables _tunables;
    private readonly List<StripPart> _left;
    private double _progress;

    private FieldStrip(IEnumerable<StripPart> parts, FieldTunables tunables)
    {
        _tunables = tunables;
        _left = [.. parts.OrderByDescending(part => part.Worth).ThenBy(part => part.Id, StringComparer.Ordinal)];
    }

    /// <summary>How many parts are left to cut off.</summary>
    public int Left => _left.Count;

    /// <summary>The parts left and the cut in hand, as a save keeps them. Setting it goes on from there.</summary>
    public FieldStripState State
    {
        get => new() { Left = [.. _left.Select(part => part.Id)], Progress = _progress };
        set
        {
            _left.RemoveAll(part => !value.Left.Contains(part.Id));
            _progress = value.Progress;
        }
    }

    /// <summary>The parts of <paramref name="ship"/> that can be cut in the field.</summary>
    public static FieldStrip Of(ShipDefinition ship, StripPricing pricing, FieldTunables tunables) =>
        new(ship.Parts.Select(part => StripPart.Of(part, pricing)).OfType<StripPart>(), tunables);

    /// <summary>
    /// Holds the strip control for <paramref name="seconds"/> more. The cut finishes after
    /// <see cref="FieldTunables.CutSeconds"/> of holding, and then the part is in <paramref name="net"/>.
    /// </summary>
    public StripStep Hold(double seconds, CargoNet net)
    {
        var next = _left.FirstOrDefault(net.Fits);
        if (next.Id is null)
        {
            _progress = 0;
            return new(null, _left.Count == 0 ? "Nothing valuable is left to cut" : "No part left fits the net", null);
        }
        _progress += seconds;
        if (_progress < _tunables.CutSeconds)
        {
            return new(null, Wording.Invariant($"Cutting {next.Id}: {_progress / _tunables.CutSeconds:0%}"), next.Id);
        }
        _progress = 0;
        _left.Remove(next);
        net.Load(next);
        return new(next, Wording.Invariant($"Cut {next.Id} ({next.Mass:#,0} kg) into the net. {net.Readout}"), next.Id);
    }

    /// <summary>Lets go of the strip control: a cut half made is dropped.</summary>
    public void Let() => _progress = 0;
}
