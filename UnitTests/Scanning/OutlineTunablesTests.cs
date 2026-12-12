using WriteOff.Core.Scanning;
using Xunit;

namespace WriteOff.UnitTests.Scanning;

public sealed class OutlineTunablesTests
{
    [Theory]
    [InlineData(1, 0.2f, 1)]
    [InlineData(1, 3, 3)]
    [InlineData(2, 6, 3)]
    public static void BlurCells_InWholeCells_NoFewerThanOne(float cell, float blur, int cells) =>
        Assert.Equal(cells, new OutlineTunables { Cell = cell, Blur = blur }.BlurCells);
}
