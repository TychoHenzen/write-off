using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>
/// What makes a saddle tank read as a tank and not as a bar: a stepped cap at each end that domes it, and straps round
/// its barrel. Each fitting is a plate of its own, bolted to the tank or to the cap before it.
/// </summary>
internal static class TankFittings
{
    /// <summary>The look of a tank's end caps, which the ship's art paints in tank metal.</summary>
    public const string CapLook = "outer-tank-cap";

    /// <summary>The look of a tank's straps, which the ship's art paints as dark steel bands.</summary>
    public const string StrapLook = "tank-strap";
    // A fitting's disc has this many sides, the same as the tank's own barrel.
    internal const int Sides = 12;

    // ASSUMPTION: two narrowing steps read as a dome from across a bay and need no curved mesh.
    private static readonly (float Share, float Thickness)[] Steps = [(0.82f, 0.45f), (0.55f, 0.35f)];

    // ASSUMPTION: three straps a third of the barrel apart make the tank look held to the hull.
    private static readonly float[] StrapsAt = [-0.3f, 0f, 0.3f];

    private const float StrapProud = 0.07f;
    private const float StrapWidth = 0.35f;

    // Each fitting reaches this far into the one it is bolted to, so that the two touch and no gap shows.
    private const float Overlap = 0.05f;

    /// <summary>The barrel of one tank: its part id, the middle of the cylinder, its length and its radius.</summary>
    public readonly record struct Barrel(string Id, Vector3 Middle, float Length, float Radius);

    /// <summary>A disc around <paramref name="middle"/>, facing along z.</summary>
    public static List<Vector3> Disc(Vector3 middle, float radius) =>
        [.. Enumerable.Range(0, Sides).Select(at => Around(middle, at, radius))];

    public static void Add(Skinning ctx, Barrel tank)
    {
        foreach (var end in new[] { 1, -1 })
        {
            Dome(ctx, tank, end);
        }

        for (var at = 0; at < StrapsAt.Length; at++)
        {
            var middle = tank.Middle + new Vector3(0, 0, StrapsAt[at] * tank.Length);
            var radius = tank.Radius + StrapProud;
            var id = $"{tank.Id}-strap-{at.ToString(null, null)}";
            var ring = 2 * MathF.PI * radius * StrapWidth;
            var fitting = new Fitting(id, StrapLook, Disc(middle, radius), StrapWidth, ring);
            Fit(ctx, fitting, new Fastening(tank.Id, tank.Middle with { Z = middle.Z }));
        }
    }

    private static void Dome(Skinning ctx, Barrel tank, int end)
    {
        var held = tank.Id;
        var reach = tank.Length / 2;
        for (var step = 0; step < Steps.Length; step++)
        {
            var (share, thickness) = Steps[step];
            var bolt = tank.Middle with { Z = tank.Middle.Z + (end * (reach - (Overlap / 2))) };
            reach += thickness - Overlap;
            var middle = tank.Middle with { Z = tank.Middle.Z + (end * (reach - (thickness / 2))) };
            var corners = Disc(middle, share * tank.Radius);
            var id = $"{tank.Id}-cap-{(end > 0 ? "a" : "b")}-{step.ToString(null, null)}";
            var face = PolygonPrism.Of(corners, thickness).Outline.Area;
            Fit(ctx, new Fitting(id, CapLook, corners, thickness, face), new Fastening(held, bolt));
            held = id;
        }
    }

    private static void Fit(Skinning ctx, Fitting fitting, Fastening fastening)
    {
        var shape = new SlabShape { Corners = fitting.Corners, Thickness = fitting.Thickness };
        var steel = MaterialMass.Of(ctx.Plan.Stats.PlateMaterial, fitting.Area * SkinSlabs.MassPerArea(ctx));
        ctx.Draft.Add(Stock.Part(PartKind.Plate, fitting.Id, shape.Bounds()) with
        {
            Slab = shape,
            Materials = [steel],
            Look = fitting.Look,
        });
        ctx.Draft.BoltAt(fitting.Id, fastening.HeldBy, fastening.Bolt);
    }

    private static Vector3 Around(Vector3 middle, int at, float radius)
    {
        var angle = 2 * MathF.PI * at / Sides;
        return middle + new Vector3(radius * MathF.Cos(angle), radius * MathF.Sin(angle), 0);
    }

    private readonly record struct Fastening(string HeldBy, Vector3 Bolt);
    private readonly record struct Fitting(string Id, string Look, List<Vector3> Corners,
        float Thickness, double Area);
}
