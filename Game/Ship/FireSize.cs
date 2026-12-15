using System;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>How big a fire is: it follows the part that burns.</summary>
public static class FireSize
{
    /// <summary>
    /// Sizes the tongues and the light of <paramref name="fire"/> to <paramref name="part"/>, clipped to the fire's
    /// reach of <paramref name="cut"/>: a tank is wrapped in tall flames, and a thin line carries a row of low ones.
    /// Returns where the middle of that space lies from the cut.
    /// </summary>
    public static Vector3 Fit(CutFire fire, Box part, Vector3 cut)
    {
        var reach = Vector3.One * fire.Reach;
        var half = part.Size.ToGodot() / 2;
        var low = (part.Center.ToGodot() - half - cut).Clamp(-reach, reach);
        var high = (part.Center.ToGodot() + half - cut).Clamp(-reach, reach);
        var size = high - low;
        var area = 2 * ((size.X * size.Y) + (size.Y * size.Z) + (size.Z * size.X));
        var sides = new[] { size.X, size.Y, size.Z }.Order().ToArray();
        var scale = fire.TongueSize * (float)Math.Sqrt(sides[1] * sides[2]);
        fire.Cover.EmissionBoxExtents = (size / 2).Max(fire.Cover.EmissionBoxExtents);
        fire.Cover.Amount = Math.Max(fire.Cover.Amount, (int)(area * fire.TonguesPerSquareMetre));
        Grow(fire.Cover, scale);
        Grow(fire.Burst, scale);
        fire.Glow.OmniRange *= scale;
        fire.Glow.LightEnergy *= scale;
        return (low + high) / 2;
    }

    private static void Grow(CpuParticles3D tongues, float scale)
    {
        tongues.ScaleAmountMin *= scale;
        tongues.ScaleAmountMax *= scale;
    }
}
