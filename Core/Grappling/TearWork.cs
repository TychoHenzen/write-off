using WriteOff.Core.Ships;

namespace WriteOff.Core.Grappling;

/// <summary>
/// The grapple's work tearing a component loose: the seconds it has pulled on its current joint. Pulling on another
/// part, or letting go, loses the work on the joint in hand, and the joints already torn stay torn.
/// </summary>
internal sealed class TearWork
{
    private readonly GrappleTunables _tunables;
    private readonly double _surge;
    private PartId? _part;
    private float _seconds;

    public TearWork(GrappleTunables tunables, double surge)
    {
        _tunables = tunables;
        _surge = surge;
    }

    /// <summary>How far along the joint in hand is, from 0 to 1, or null while the grapple tears nothing.</summary>
    public float? Fraction => _part is null ? null : MathF.Min(1, _seconds / _tunables.TearSeconds);

    /// <summary>
    /// Pulls <paramref name="heldSeconds"/> more on what the ray is on. When that is a part the grapple can tear loose
    /// and the joint in hand takes no more, the joint tears out.
    /// </summary>
    /// <returns>The tear, or null when no joint tore out this tick.</returns>
    public Severance? Step(StructureGraph graph, GrappleSight? sight, float heldSeconds)
    {
        if (sight is not { Verdict: HookVerdict.Tearable } || heldSeconds <= 0)
        {
            _part = null;
            return null;
        }

        var part = sight.Target.Part;
        _seconds = (_part == part ? _seconds : 0) + heldSeconds;
        _part = part;
        if (_seconds < _tunables.TearSeconds)
        {
            return null;
        }

        _seconds -= _tunables.TearSeconds;
        var torn = Tearing.Tear(graph, part, _tunables.TearCondition);
        return Surging.After(torn, _surge);
    }
}
