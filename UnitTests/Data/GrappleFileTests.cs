using System.Numerics;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped grapple file loads, and its numbers fit every hauler the bay may start with.</summary>
public sealed class GrappleFileTests
{
    private static readonly GrappleTunables Grapple = DataFile.Load<GrappleTunables>("grapple.json");

    [Theory]
    [MemberData(nameof(Haulers.All), MemberType = typeof(Haulers))]
    public static void GrappleJson_Cap_EveryPartOfTheHaulerButTheKeelIsLightEnough(string name)
    {
        var hauler = Haulers.Graph(name);

        var tooHeavy = hauler.Parts.Where(part => new Piece([part]).Mass > Grapple.MaxMass).Select(part => part.Id);

        Assert.Equal([hauler.Keel], tooHeavy);
    }

    [Theory]
    [MemberData(nameof(Haulers.All), MemberType = typeof(Haulers))]
    public static void GrappleJson_Cap_EveryPartButTheKeelStillHookableOnceLancedFree(string name)
    {
        var hauler = Haulers.Graph(name);

        var refused = hauler.Parts
            .Select(part => part.Id)
            .Where(part => part != hauler.Keel && LancedFree(hauler, part).Verdict != HookVerdict.Hookable);

        Assert.Empty(refused);
    }

    [Fact]
    public static void GrappleJson_Tear_OneSecondAndTwentyPointsForEachJoint() =>
        Assert.Equal((1f, 0.2), (Grapple.TearSeconds, Grapple.TearCondition));

    [Fact]
    public static void GrappleJson_Range_ReachesFurtherThanTheTools() =>
        Assert.True(Grapple.Range > DataFile.Load<ToolTunables>("tools.json").Reach);

    // The sight on a part once the lance has cut every joint that held it.
    private static GrappleSight LancedFree(StructureGraph hauler, PartId part)
    {
        var slag = DataFile.Load<ToolTunables>("tools.json").Cutter.LanceSlag;
        var cut = hauler.JointsOf(part)
            .Aggregate(hauler, (graph, joint) => Severing.Sever(graph, joint.Id, slag).Graph);
        return GrappleSight.Of(cut, new GrappleTarget(part, Vector3.Zero, 1), Grapple);
    }
}
