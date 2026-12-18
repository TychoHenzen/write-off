using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Grappling;

/// <summary>
/// The suit's grapple: what its ray is on and the piece it holds. Hold the use key to hook a free piece and keep it
/// on the tether; let go and the piece flies on as it was moving. The interface feeds it one physics tick at a time
/// and applies the pull it returns.
/// </summary>
public sealed class Grapple(GrappleTunables tunables)
{
    private readonly GrappleTunables _tunables = tunables;
    private readonly TearWork _tear = new(tunables);

    // Set when the piece is thrown or let go while the use key may still be down, so it is not hooked straight back.
    private bool _waitForKeyUp;

    /// <summary>How far the hook flies, in metres.</summary>
    public float Range => _tunables.Range;

    /// <summary>The heaviest piece the grapple moves, in kg.</summary>
    public double MaxMass => _tunables.MaxMass;

    /// <summary>What the ray is on this tick, or null when it is on nothing of the ship within range.</summary>
    public GrappleSight? Sight { get; private set; }

    /// <summary>The hooked piece, or null when the grapple holds nothing.</summary>
    public Tether? Tether { get; private set; }

    /// <summary>How far the pull has torn the joint in hand, from 0 to 1, or null while it tears nothing.</summary>
    public float? TearFraction => _tear.Fraction;

    /// <summary>
    /// One tick with the ray on <paramref name="target"/>, and the use key held for <paramref name="heldSeconds"/> of
    /// it, 0 when the key is up. While the key is down and the grapple holds nothing, it hooks the piece in sight if
    /// that piece is free and light enough, with the tether at the hook's distance. Letting go releases the piece,
    /// and so does the strip bench taking the hooked part apart. After a throw or a release it hooks nothing more
    /// until the key has come up. On a component still joined to the ship, the held key tears its joints out, one for
    /// each <see cref="GrappleTunables.TearSeconds"/>.
    /// </summary>
    /// <returns>The joint that tore out this tick, which the interface shows; otherwise null.</returns>
    public Severance? Step(StructureGraph graph, GrappleTarget? target, float heldSeconds)
    {
        Sight = Looked(graph, target);
        LetGoOfStripped(graph);
        _waitForKeyUp = _waitForKeyUp && heldSeconds > 0;
        var torn = _tear.Step(graph, Sight, Tether is null && !_waitForKeyUp ? heldSeconds : 0);
        // The last joint that tears out frees the part, so it is hooked at once while the key is held.
        Sight = torn is null ? Sight : Looked(torn.Graph, target);
        Tether = heldSeconds <= 0 || _waitForKeyUp ? null : Tether ?? Hooked(Sight);
        return torn;
    }

    /// <summary>Lets the piece go. It keeps the velocity it has.</summary>
    public void Release()
    {
        Tether = null;
        _waitForKeyUp = true;
    }

    /// <summary>Turns the reel <paramref name="notches"/>: positive takes in, negative pays out.</summary>
    public void Reel(int notches) => Tether = Tether?.Reeled(notches, _tunables);

    /// <summary>
    /// Lets the piece go with a shove along <paramref name="aim"/>, a unit vector. A light piece leaves at the throw
    /// speed; a heavy one gets the throw's full impulse and leaves slower.
    /// </summary>
    /// <returns>The velocity the throw adds to the piece, or zero when the grapple holds nothing.</returns>
    public Vector3 Throw(Vector3 aim)
    {
        var mass = Tether?.Mass ?? double.PositiveInfinity;
        Release();
        return aim * (float)Math.Min(_tunables.ThrowSpeed, _tunables.ThrowImpulse / mass);
    }

    /// <summary>The force on the hooked piece at the hook this tick, or zero when the grapple holds nothing.</summary>
    public Vector3 Pull(TetherEnds ends) => Tether?.Pull(ends, _tunables) ?? Vector3.Zero;

    private GrappleSight? Looked(StructureGraph graph, GrappleTarget? target) =>
        target is null ? null : GrappleSight.Of(graph, target, _tunables);

    // The strip bench takes a part apart even while it is on the hook.
    private void LetGoOfStripped(StructureGraph graph)
    {
        if (Tether is not null && !graph.Has(Tether.Part))
        {
            Release();
        }
    }

    private Tether? Hooked(GrappleSight? sight) => sight?.Verdict != HookVerdict.Hookable ? null : new Tether
    {
        Part = sight.Target.Part,
        Anchor = sight.Target.Anchor,
        Length = Math.Min(sight.Target.Distance, _tunables.Range),
        Mass = sight.Piece.Mass,
    };
}
