using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>
/// The cut at x = 0.5 runs 1.98 m across <see cref="ShipFiles.Chain"/>'s plate, which assembly trims by 1 cm a side.
/// The precision cutter takes 2 s a metre and the lance 0.75 s, leaving 4 kg of slag.
/// </summary>
public sealed class SliceJobTests
{
    private static readonly ToolTunables Set = ToolNumbers.Set;

    private static readonly ToolSelection Precision = new(ToolKind.Cutter, CutterMode.Precision);

    private static readonly ToolSelection Lance = new(ToolKind.Cutter, CutterMode.Lance);

    private static readonly PlateCut Across = Slicing.Cut(ShipFiles.Chain, Plates.AtX("plate", 0.5f))!;

    [Fact]
    public static void For_Driver_None() => Assert.Null(SliceJob.For(ToolSelection.Start, Across, Set));

    [Fact]
    public static void For_Grapple_None() =>
        Assert.Null(SliceJob.For(new ToolSelection(ToolKind.Grapple, CutterMode.Precision), Across, Set));

    [Fact]
    public static void For_Precision_TimeByLengthAndNoSlag()
    {
        var job = SliceJob.For(Precision, Across, Set)!;

        Assert.Equal(3.96, job.Seconds, 4);
        Assert.Equal(0, job.Slag);
        Assert.Equal(Across.Slice, job.Slice);
    }

    [Fact]
    public static void For_Lance_FasterWithSlag()
    {
        var job = SliceJob.For(Lance, Across, Set)!;

        Assert.Equal(1.485, job.Seconds, 4);
        Assert.Equal(4, job.Slag);
    }

    [Fact]
    public static void For_SliverSmallerThanTheMinimum_None() =>
        Assert.Null(SliceJob.For(Precision, Slicing.Cut(ShipFiles.Chain, Plates.AtX("plate", 0.98f))!, Set));

    [Fact]
    public static void Perform_SlicesThePlate()
    {
        var sliced = SliceJob.For(Precision, Across, Set)!.Perform(ShipFiles.Chain);

        Assert.Equal(new PartId("plate-cut1"), sliced.Offcut);
        Assert.Equal(ShipFiles.Chain.Parts.Count + 1, sliced.Graph.Parts.Count);
    }
}
