using FsCheck;
using FsCheck.Fluent;
using WriteOff.Core.Ships;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Ships;

/// <summary>
/// <see cref="ShipFiles.Chain"/>'s plate weighs 100 kg. Assembly trims a 1 cm clearance off each edge, so its outline
/// runs from -0.99 to 0.99. Sliced at x = 0.5, the plate keeps the 1.49 m on its side and the offcut gets 0.49 m.
/// </summary>
public sealed class SlicingMassTests
{
    private const double Side = 1.98;

    private static readonly StructureGraph Chain = ShipFiles.Chain;

    private static readonly PartId Plate = new("plate");

    private static readonly PartId Offcut = new("plate-cut1");

    [Fact]
    public static void Slice_AcrossThePlate_MassSplitsByArea()
    {
        var after = Slicing.Slice(Chain, Plates.AtX("plate", 0.5f), 0).Graph;

        Assert.Equal(100 * 1.49 / Side, after.Part(Plate).Mass, 4);
        Assert.Equal(100 * 0.49 / Side, after.Part(Offcut).Mass, 4);
    }

    [Fact]
    public static void Slice_WithSlag_HalfOnEachHalf()
    {
        var after = Slicing.Slice(Chain, Plates.AtX("plate", 0.5f), 4).Graph;

        Assert.Equal([2, 2], new[] { Plate, Offcut }.Select(id => after.Part(id).Slag));
    }

    [Fact]
    public static void Slice_PlateWithSlag_OldSlagSplitsByArea()
    {
        var parts = Chain.Parts.Select(part => part.Id == Plate ? part with { Slag = 4 } : part);
        var slagged = new StructureGraph(Chain.Keel, parts, Chain.Joints);

        var after = Slicing.Slice(slagged, Plates.AtX("plate", 0.5f), 0).Graph;

        Assert.Equal(4 * 1.49 / Side, after.Part(Plate).Slag, 4);
        Assert.Equal(4 * 0.49 / Side, after.Part(Offcut).Slag, 4);
    }

    // Lines at every 15 degrees through a grid of points that takes in the plate's corners and edges, so some run
    // through corners or along edges. Those that leave nothing on one side cannot slice, and Cut says so.
    [Fact]
    public static void Slice_AnyPlaneAcrossThePlate_ConservesAreaAndMass() =>
        Prop.ForAll(
                Gen.Choose(-4, 4).Zip(Gen.Choose(-4, 4)).Zip(Gen.Choose(0, 23)).ToArbitrary(),
                pick =>
                {
                    var (x, z) = (pick.Item1.Item1 * 0.2475f, pick.Item1.Item2 * 0.2475f);
                    var slice = Plates.Through(x, z, pick.Item2 * 15);
                    return Slicing.Cut(Chain, slice) is null || Conserves(Slicing.Slice(Chain, slice, 3));
                })
            .QuickCheckThrowOnFailure();

    private static bool Conserves(Sliced sliced)
    {
        var area = new[] { sliced.Part, sliced.Offcut }.Sum(id => sliced.Graph.Part(id).Shape.Outline.Area);
        var mass = sliced.Graph.Parts.Sum(part => part.Mass) - Chain.Parts.Sum(part => part.Mass);
        var areaKept = Math.Abs(area - Chain.Part(Plate).Shape.Outline.Area) < 1e-4;
        return sliced.Graph.Parts.Count == Chain.Parts.Count + 1 && areaKept && Math.Abs(mass - 3) < 1e-6;
    }
}
