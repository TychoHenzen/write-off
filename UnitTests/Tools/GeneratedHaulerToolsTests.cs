using System.Numerics;
using WriteOff.Core.Grappling;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

/// <summary>The tools on the haulers of the first 24 seeds, with the shipped tunables.</summary>
public sealed class GeneratedHaulerToolsTests
{
    private static readonly ToolTunables Tools = DataFile.Load<ToolTunables>("tools.json");

    public static TheoryData<int> Seeds() => [.. Enumerable.Range(1, 24)];

    [Theory]
    [MemberData(nameof(Seeds))]
    public static void SeverJobs_GeneratedHauler_CutterTakesEveryJointAndDriverAllButWelds(int seed)
    {
        var joints = Hauled.Graph(seed).Joints;
        var driver = ToolSelection.Start;
        var precision = driver.After(ToolControls.SelectCutter);
        var lance = precision.After(ToolControls.SwitchCutterMode);

        Assert.All(joints, joint => Assert.NotNull(SeverJob.For(precision, joint, Tools)));
        Assert.All(joints, joint => Assert.NotNull(SeverJob.For(lance, joint, Tools)));
        Assert.All(joints, joint =>
            Assert.Equal(joint.Kind == JointKind.Weld, SeverJob.For(driver, joint, Tools) is null));
        Assert.Contains(joints, joint => joint.Kind != JointKind.Weld);
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public static void SliceJobs_GeneratedHauler_BothCutterModesSliceAPlateInTwo(int seed)
    {
        var graph = Hauled.Graph(seed);
        var precision = ToolSelection.Start.After(ToolControls.SelectCutter);
        var cut = graph.Parts.Select(plate => Across(graph, plate)).OfType<PlateCut>().First();

        foreach (var mode in new[] { precision, precision.After(ToolControls.SwitchCutterMode) })
        {
            var job = SliceJob.For(mode, cut, Tools);

            Assert.NotNull(job);
            Assert.Equal(graph.Parts.Count + 1, job.Perform(graph).Graph.Parts.Count);
        }
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public static void GrappleSight_GeneratedHaulerCutApart_HooksEveryPieceButTheKeel(int seed)
    {
        var tunables = DataFile.Load<GrappleTunables>("grapple.json");
        var apart = Apart(Hauled.Graph(seed));

        Assert.All(apart.Parts.Where(part => part.Id != apart.Keel), part => Assert.Equal(
            HookVerdict.Hookable,
            GrappleSight.Of(apart, new GrappleTarget(part.Id, part.Shape.Centroid, 1), tunables).Verdict));
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public static void ColourOf_GeneratedHauler_PaintsEveryPart(int seed)
    {
        var overlay = new MaterialOverlay(DataFile.Load<SortingRules>("sorting.json").Catalog);

        Assert.All(Hauled.Graph(seed).Parts, part =>
            Assert.Contains(MaterialOverlay.Shows(part), overlay.Materials));
    }

    // A slice through the middle of a part, or null when the part is not a plate the cutter may slice.
    private static PlateCut? Across(StructureGraph graph, Part part)
    {
        var normal = Vector3.Normalize(Vector3.Cross(part.Shape.Normal, new Vector3(0.3f, 0.5f, 0.8f)));
        var plane = new Plane(normal, -Vector3.Dot(normal, part.Shape.Centroid));
        var cut = Slicing.Cut(graph, new PartSlice(part.Id, plane));
        return cut?.SmallerArea >= Tools.Cutter.Slice.MinArea ? cut : null;
    }

    private static StructureGraph Apart(StructureGraph graph) =>
        graph.Joints.Aggregate(graph, (now, joint) => Severing.Sever(now, joint.Id, 0).Graph);
}
