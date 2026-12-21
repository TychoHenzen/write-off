using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Shuttle;

/// <summary>
/// What collisions have done to a wreck in tow. A hit above <see cref="TowTunables.CrushSpeed"/> crushes the parts
/// near it, and a crushed part is worth only a share of what it was.
/// </summary>
public sealed class WreckDamage
{
    private readonly IReadOnlyList<WreckPart> _parts;
    private readonly TowTunables _tunables;
    private readonly HashSet<PartId> _crushed = [];

    private WreckDamage(IReadOnlyList<WreckPart> parts, TowTunables tunables)
    {
        _parts = parts;
        _tunables = tunables;
    }

    /// <summary>How many parts the wreck has.</summary>
    public int Parts => _parts.Count;

    /// <summary>How many parts are crushed.</summary>
    public int Crushed => _crushed.Count;

    /// <summary>The crushed parts, which a save keeps. Setting it crushes those and no others.</summary>
    public IReadOnlyList<PartId> CrushedParts
    {
        get => [.. _crushed.OrderBy(part => part.Value, StringComparer.Ordinal)];
        set
        {
            _crushed.Clear();
            _crushed.UnionWith(value);
        }
    }

    /// <summary>What the wreck is worth now, in credits.</summary>
    public double Value => _parts.Sum(Worth);

    /// <summary>What the crushed parts cost the wreck, in credits.</summary>
    public double Lost => _parts.Sum(part => part.Worth) - Value;

    /// <summary>The wreck of <paramref name="ship"/>, its parts priced by <paramref name="prices"/>.</summary>
    public static WreckDamage Of(ShipDefinition ship, ValueTunables prices, TowTunables tunables) => new(
        [.. ship.Parts.Select(part => Priced(part, prices))],
        tunables);

    /// <summary>
    /// A hit crushes the parts it reaches, or the nearest part when it reaches none. A hit below the crush speed
    /// crushes nothing. The parts it newly crushes are returned: a crushed part is not crushed twice.
    /// </summary>
    /// <param name="point">Where the wreck was hit, in metres in the wreck's frame.</param>
    /// <param name="speed">How fast the wreck hit, in m/s.</param>
    public IReadOnlyList<WreckPart> Hit(Vector3 point, float speed)
    {
        if (speed < _tunables.CrushSpeed)
        {
            return [];
        }

        var reach = speed * _tunables.CrushReach;
        var near = _parts.Where(part => Gap(part, point) <= reach).ToList();
        var struck = near.Count > 0 ? near : [_parts.MinBy(part => Gap(part, point))];
        var fresh = struck.Where(part => !_crushed.Contains(part.Id)).ToList();
        _crushed.UnionWith(fresh.Select(part => part.Id));
        return fresh;
    }

    private static WreckPart Priced(PartDefinition part, ValueTunables prices) =>
        new(new PartId(part.Id), new(part.Center, part.Size), prices.PartWorth(part));

    private double Worth(WreckPart part) =>
        _crushed.Contains(part.Id) ? part.Worth * _tunables.CrushedWorth : part.Worth;

    private static float Gap(WreckPart part, Vector3 point) => Vector3.Distance(part.Space.ClosestPoint(point), point);
}
