using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation.Hull;

/// <summary>Flares a bell out behind each engine at the stern, bolted to the engine's rear face.</summary>
internal static class EngineBells
{
    private const string EngineLook = "drive";

    public static void Add(Skinning ctx)
    {
        var engines = ctx.Draft.Parts.Where(part => part.Look == EngineLook).ToList();
        foreach (var engine in engines)
        {
            Bell(ctx, engine);
        }
    }

    private static void Bell(Skinning ctx, PartDefinition engine)
    {
        var sides = ctx.Skin.BellSides;
        var mouth = Mouth(ctx, engine);
        var bands = SkinLoft.Add(ctx, $"{SkinParts.Prefix}bell-{engine.Id}", [mouth, Flared(ctx, mouth)]);
        foreach (var at in new[] { 0, sides / 2 })
        {
            ctx.Draft.JoinAt(JointKind.Bolt, engine.Id, bands[0].Slabs[at], mouth.Corner(at));
        }
    }

    // The engine's rear face inscribed with the bell's sides, with a corner at the middle of each of its edges.
    private static Station Mouth(Skinning ctx, PartDefinition engine)
    {
        var (middle, half) = (new Vector2(engine.Center.X, engine.Center.Y), engine.Size / 2);
        var sides = ctx.Skin.BellSides;
        var ring = Enumerable.Range(0, sides).Select(at => MathF.Tau * at / sides)
            .Select(angle => middle + new Vector2(half.X * MathF.Cos(angle), half.Y * MathF.Sin(angle)));
        return new Station(engine.Center.Z + half.Z, middle, [.. ring]);
    }

    private static Station Flared(Skinning ctx, Station mouth) =>
        mouth.Scaled(ctx.Skin.BellFlare).At(mouth.Z + ctx.Skin.BellLength);
}
