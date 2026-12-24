using System.Numerics;
using WriteOff.Core.Generation;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>The engine bells of the 12-seed batch, for checks of their shape.</summary>
internal static class NozzleBells
{
    /// <summary>One bell: the seed of its ship, its engine and the slabs of its walls, not its throat's disc.</summary>
    public sealed record Bell(int Seed, PartDefinition Engine, IReadOnlyList<PartDefinition> Walls)
    {
        /// <summary>The corners of the ring at the throat, the stern's end of the bell.</summary>
        public IReadOnlyList<Vector3> Throat => Ring(corners => corners.Min(corner => corner.Z));

        /// <summary>The corners of the ring at the exit, the far end of the bell.</summary>
        public IReadOnlyList<Vector3> Exit => Ring(corners => corners.Max(corner => corner.Z));

        public string Name => $"seed {Seed}: {Engine.Id}";

        private List<Vector3> Ring(Func<IEnumerable<Vector3>, float> at)
        {
            var corners = this.Walls.SelectMany(slab => slab.Slab!.Corners).ToList();
            return [.. corners.Where(corner => Math.Abs(corner.Z - at(corners)) < 0.01f)];
        }
    }

    public static IEnumerable<Bell> All() => Enumerable.Range(1, 12).SelectMany(seed => Of(seed));

    public static float Width(IEnumerable<Vector3> corners) => corners.Max(c => c.X) - corners.Min(c => c.X);

    public static float Height(IEnumerable<Vector3> corners) => corners.Max(c => c.Y) - corners.Min(c => c.Y);

    private static IEnumerable<Bell> Of(int seed)
    {
        var parts = Hauled.Definition(seed).Parts;
        return parts.Where(part => part.Look == "drive").Select(engine => new Bell(seed, engine, [.. parts.Where(
            part => part.Slab is not null
                && part.Id.StartsWith($"{SkinParts.Prefix}bell-{engine.Id}-", StringComparison.Ordinal)
                && !part.Id.EndsWith("-disc", StringComparison.Ordinal))]));
    }
}
