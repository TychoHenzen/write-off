using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Generation;

/// <summary>Every engine bell is a round nozzle: sixteen sides or more, a narrow throat and a curved flare.</summary>
public sealed class HullNozzleTests
{
    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_CutsEveryBellWithSixteenSidesOrMore()
    {
        foreach (var bell in NozzleBells.All())
        {
            var sides = Hauled.Tunables.Makers.For(Hauled.Ship(bell.Seed).Stats.Maker).Skin.Bell.Sides;
            var first = bell.Walls.Count(slab => slab.Id.Contains($"{bell.Engine.Id}-0-", StringComparison.Ordinal));

            Assert.True(sides >= 16, $"{bell.Name} has {sides} sides");
            Assert.Equal(sides, first);
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_LoftsEveryBellInAtLeastFourRings()
    {
        foreach (var bell in NozzleBells.All())
        {
            var rings = bell.Walls.SelectMany(slab => slab.Slab!.Corners)
                .Select(corner => MathF.Round(corner.Z, 2)).Distinct().Count();

            Assert.True(rings >= 4, $"{bell.Name} has {rings} rings");
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_FlaresEveryExitToAtLeastOnePointEightTimesItsThroat()
    {
        foreach (var bell in NozzleBells.All())
        {
            var ratio = NozzleBells.Width(bell.Exit) / NozzleBells.Width(bell.Throat);

            Assert.True(ratio >= 1.8f - 0.01f, $"{bell.Name} flares {ratio} times");
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_MakesEveryExitRound()
    {
        foreach (var bell in NozzleBells.All())
        {
            var (wide, high) = (NozzleBells.Width(bell.Exit), NozzleBells.Height(bell.Exit));

            Assert.True(Math.Abs(wide - high) < 0.1f * wide, $"{bell.Name} is {wide} m wide and {high} m high");
        }
    }

    [Fact]
    [Trait("Example", "E9")]
    public static void Define_TheBatch_LengthensEveryBellToItsExitAndTheFloor()
    {
        foreach (var bell in NozzleBells.All())
        {
            var length = bell.Exit.Max(corner => corner.Z) - bell.Throat.Min(corner => corner.Z);
            var diameter = Math.Max(NozzleBells.Width(bell.Exit), NozzleBells.Height(bell.Exit));

            Assert.True(length >= 1.2f * diameter - 0.01f, $"{bell.Name} is {length} m for {diameter} m");
            Assert.True(length >= 2.5f - 0.01f, $"{bell.Name} is {length} m long");
        }
    }
}
