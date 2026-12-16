using WriteOff.Core.Survival;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Survival;

/// <summary>How a rested player's breaths differ from one another.</summary>
public sealed class BreathVariationTests
{
    private const int InARow = 10;

    [Theory]
    [Trait("Example", "E3")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(187)]
    public static void NextSpeed_TenRestedBreathsInARow_VaryWithoutStraying(int seed)
    {
        var tunables = DataFile.Load<BreathingTunables>("breathing.json");
        var variation = new BreathVariation(tunables.BreathVariation, seed);

        var speeds = Enumerable.Range(0, 100).Select(_ => variation.NextSpeed()).ToArray();

        Assert.All(speeds, speed => Assert.InRange(speed, 0.9, 1.1));
        var lengths = speeds.Select(speed => tunables.BreathSeconds(0) / speed).ToArray();
        Assert.All(lengths, length => Assert.InRange(length, 3.6, 4.4));
        var starts = Enumerable.Range(0, lengths.Length - InARow + 1);
        Assert.All(
            starts.Select(start => lengths.Skip(start).Take(InARow).ToArray()),
            ten => Assert.True(ten.Max() - ten.Min() >= 0.4, $"ten breaths differ by {ten.Max() - ten.Min()} s"));
        Assert.All(speeds.Zip(speeds.Skip(1)), pair => Assert.NotEqual(pair.First, pair.Second));
    }
}
