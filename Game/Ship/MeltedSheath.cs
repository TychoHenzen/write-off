using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// The rings of a melted cable's sheath along its sagging line. The sheath slumps toward its underside and is lumpy
/// with blisters. In each bare stretch it shrinks inside the copper core, so the core shows there, and at the
/// stretch's ends it bunches up into a lip where it melted back.
/// </summary>
internal sealed class MeltedSheath
{
    private const int Sides = 14;
    private const float RingsPerMetre = 30;

    // The underside hangs lower than the top by this share of the radius, as melted plastic flows down.
    private const float Slump = 0.35f;

    // Inside a bare stretch the sheath is this share of its radius, inside the core. Its lip is this long, in metres,
    // and swells it by this share.
    private const float Hidden = 0.2f;
    private const float Lip = 0.05f;
    private const float LipSwell = 0.4f;

    private readonly CableLine _line;
    private readonly SheathBlisters _blisters;
    private readonly Color _colour;

    public MeltedSheath(CableLine line, Color colour)
    {
        _line = line;
        _blisters = new SheathBlisters(line);
        _colour = colour;
    }

    public CableLine Line => _line;

    /// <summary>
    /// The rings from end to end, closed at both. A ring's colour is the cable's own, with an alpha of 1 where the
    /// sheath melted through, at a lip.
    /// </summary>
    public IReadOnlyList<TubeRing> Rings()
    {
        var count = Math.Max(1, (int)MathF.Ceiling(_line.Length * RingsPerMetre));
        var rings = Enumerable.Range(0, count + 1).Select(ring => Ring(_line.Length * ring / count));
        return [Cap(0), .. rings, Cap(_line.Length)];
    }

    /// <summary>The lowest point of the sheath at <paramref name="at"/>, where melt drips from.</summary>
    public Vector3 Underside(float at) => _line.Centre(at) + (Vector3.Down * (_line.Radius * (1 + Slump)));

    /// <summary>Whether the sheath melted back at <paramref name="at"/>, which leaves nothing to drip there.</summary>
    public bool IsBare(float at) => _line.BareGap(at) < Lip;

    private TubeRing Ring(float at)
    {
        var centre = _line.Centre(at);
        var gap = _line.BareGap(at);
        var cover = gap < 0 ? Hidden : 1 + (LipSwell * MathF.Max(0, 1 - (gap / Lip)));
        var points = _line.Spokes(at, Sides)
            .Select(spoke => centre + (spoke.Outward * (Thickness(at, spoke) * cover)));
        return new TubeRing(points.ToList(), new Color(_colour, gap < Lip ? 1 : 0));
    }

    private float Thickness(float at, Spoke spoke)
    {
        var down = MathF.Max(0, spoke.Outward.Dot(Vector3.Down));
        return _line.Radius * (1 + (Slump * down * down) + _blisters.Rise(at, spoke.Angle));
    }

    private TubeRing Cap(float at) =>
        new TubeRing(Enumerable.Repeat(_line.Centre(at), Sides).ToList(), new Color(_colour, 0));
}
