using System.Numerics;
using WriteOff.Core.Geometry;
using Xunit;

namespace WriteOff.UnitTests.Geometry;

public sealed class ModelChoiceTests
{
    // The crates of Data/generator.json: 1.8 m across, 1.4, 1.8, 2.6 and 3.2 m tall, 2.2 m long but 2.8 for the tall.
    private static readonly Box[] Crates =
    [
        new(Vector3.Zero, new Vector3(1.8f, 1.4f, 2.2f)),
        new(Vector3.Zero, new Vector3(1.8f, 1.8f, 2.2f)),
        new(Vector3.Zero, new Vector3(1.8f, 2.6f, 2.2f)),
        new(Vector3.Zero, new Vector3(1.8f, 3.2f, 2.8f)),
    ];

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public static void Best_BoxAtAModelsProportions_ChoosesThatModel(int which)
    {
        var part = new Box(new Vector3(10, 4, -2), Crates[which].Size);

        Assert.Equal(which, ModelChoice.Best(Crates, part));
    }

    [Fact]
    public static void Best_BoxBetweenTwoModels_ChoosesTheCloserProportions()
    {
        var part = new Box(Vector3.Zero, new Vector3(1.8f, 3.0f, 2.8f));

        Assert.Equal(3, ModelChoice.Best(Crates, part));
    }

    [Fact]
    public static void Best_ModelsFillEqually_ChoosesTheFirst()
    {
        var part = new Box(Vector3.Zero, new Vector3(2, 2, 2));

        Assert.Equal(0, ModelChoice.Best([Crates[1], Crates[1]], part));
    }

    [Fact]
    public static void Best_NoModel_Throws()
    {
        Assert.Throws<ArgumentException>(() => ModelChoice.Best([], Crates[0]));
    }
}
