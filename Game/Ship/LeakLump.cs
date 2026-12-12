using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// The lump of fluid that leaked out of a pipe and froze around the leak: it swells out of the pipe at one spot along
/// it, thickest at the leak and heaviest on its underside, and is uneven all over. Away from the leak it sinks back
/// into the pipe, so the rest of the pipe stays bare. It closes on the pipe's middle line at both ends.
/// </summary>
internal sealed class LeakLump
{
    private const int Sides = 20;
    private const int RingCount = 28;
    private const int Salt = 11;

    // Where along the pipe the leak lies, as a share of its length: from this share, plus up to the spread.
    private const float From = 0.3f;
    private const float Spread = 0.4f;

    // How far the lump runs along the pipe either side of the leak, and how far out from the pipe's middle line it
    // reaches at its thickest, as shares of the pipe's radius.
    private const float HalfLength = 3.6f;
    private const float Thickest = 3f;

    // The underside hangs heavier than the top by this share of the thickness, as the fluid ran down before it froze.
    private const float Sag = 0.4f;

    // The waves that make the lump uneven: how many times each runs around the pipe and along the lump, and how far it
    // swells the lump, as a share of its thickness.
    private static readonly LumpWave[] Waves = [new(2, 3, 0.12f), new(3, -4, 0.08f), new(5, 6, 0.05f)];

    private readonly RunLine _line;
    private readonly float[] _phases;

    // How far along the pipe the leak lies, in metres.
    private readonly float _at;

    public LeakLump(RunLine line, Color colour)
    {
        _line = line;
        Colour = colour;
        _at = line.Length * (From + (Spread * line.Scatter.Share(0, Salt)));
        _phases = [.. Enumerable.Range(1, Waves.Length).Select(index => Mathf.Tau * line.Scatter.Share(index, Salt))];
    }

    public RunLine Line => _line;

    /// <summary>The colour of the fluid that froze.</summary>
    public Color Colour { get; }

    /// <summary>The rings from one end of the lump to the other, in the fluid's colour.</summary>
    public IReadOnlyList<TubeRing> Rings() =>
        [.. Enumerable.Range(0, RingCount + 1).Select(ring => Ring(-1 + (2f * ring / RingCount)))];

    /// <summary>
    /// The point on the lump's surface in the direction of <paramref name="spoke"/>, at <paramref name="share"/> of
    /// the way from the leak to one end of the lump: -1 at its start, 1 at its end.
    /// </summary>
    public Vector3 Surface(float share, Spoke spoke) => Centre(share) + (spoke.Outward * Thickness(share, spoke));

    private TubeRing Ring(float share) =>
        new([.. _line.Spokes(Sides).Select(spoke => Surface(share, spoke))], Colour);

    private Vector3 Centre(float share) => _line.Centre(_at + (share * _line.Radius * HalfLength));

    private float Thickness(float share, Spoke spoke)
    {
        var swell = MathF.Sqrt(MathF.Max(0, 1 - (share * share)));
        var down = MathF.Max(0, spoke.Outward.Dot(Vector3.Down));
        var uneven = 1 + Waves.Select((wave, index) => wave.Rise(share, spoke.Angle + _phases[index])).Sum();
        return _line.Radius * Thickest * swell * uneven * (1 + (Sag * down * down));
    }

    private readonly record struct LumpWave(int Around, int Along, float Height)
    {
        public float Rise(float share, float angle) =>
            this.Height * MathF.Sin((this.Around * angle) + (this.Along * share));
    }
}
