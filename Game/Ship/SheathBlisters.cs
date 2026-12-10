using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// The blisters the heat raised on a melted cable's sheath: lumps scattered along it and around it, each a smooth
/// bump that rises out of the sheath and falls back into it.
/// </summary>
internal sealed class SheathBlisters
{
    // How many lumps a metre of cable has, how high each rises as a share of the cable's radius, how long it runs
    // along the cable in metres, and how far around it in radians.
    private const float PerMetre = 6;
    private const float LowestRise = 0.25f;
    private const float RiseSpread = 0.55f;
    private const float ShortestRun = 0.03f;
    private const float RunSpread = 0.06f;
    private const float Around = 0.8f;
    private const int Salt = 2;

    private readonly List<Blister> _blisters;

    public SheathBlisters(CableLine line)
    {
        var scatter = line.Scatter;
        _blisters = Enumerable.Range(0, (int)MathF.Round(line.Length * PerMetre))
            .Select(index => new Blister(
                line.Length * scatter.Share(index, Salt),
                Mathf.Tau * scatter.Share(index, Salt + 1),
                LowestRise + (RiseSpread * scatter.Share(index, Salt + 2)),
                ShortestRun + (RunSpread * scatter.Share(index, Salt + 3))))
            .ToList();
    }

    /// <summary>How far the sheath rises at <paramref name="at"/> metres along, as a share of the radius.</summary>
    public float Rise(float at, float angle) => _blisters.Sum(blister => blister.Rise(at, angle));

    private readonly record struct Blister(float At, float Angle, float Height, float Run)
    {
        public float Rise(float at, float angle)
        {
            var along = (at - this.At) / this.Run;
            var around = Mathf.Wrap(angle - this.Angle, -MathF.PI, MathF.PI) / Around;
            return this.Height * MathF.Exp(-((along * along) + (around * around)));
        }
    }
}
