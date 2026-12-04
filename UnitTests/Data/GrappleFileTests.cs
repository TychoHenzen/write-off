using System.Numerics;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>The shipped grapple file loads, and its numbers fit the hauler the bay starts with.</summary>
public sealed class GrappleFileTests
{
    private static readonly GrappleTunables Grapple = DataFile.Load<GrappleTunables>("grapple.json");

    private static readonly StructureGraph Hauler = ShipAssembly.Assemble(
        DataFile.Load<ShipDefinition>("hauler.json"),
        DataFile.Load<StructureTunables>("structure.json"),
        "hauler.json");

    [Fact]
    public static void GrappleJson_Cap_EveryPartOfTheHaulerButTheKeelIsLightEnough()
    {
        var tooHeavy = Hauler.Parts.Where(part => new Piece([part]).Mass > Grapple.MaxMass).Select(part => part.Id);

        Assert.Equal([Hauler.Keel], tooHeavy);
    }

    [Fact]
    public static void GrappleJson_Cap_EveryPartButTheKeelStillHookableOnceLancedFree()
    {
        var refused = Hauler.Parts
            .Select(part => part.Id)
            .Where(part => part != Hauler.Keel && LancedFree(part).Verdict != HookVerdict.Hookable);

        Assert.Empty(refused);
    }

    [Fact]
    public static void GrappleJson_Range_ReachesFurtherThanTheTools() =>
        Assert.True(Grapple.Range > DataFile.Load<ToolTunables>("tools.json").Reach);

    // The sight on a part once the lance has cut every joint that held it.
    private static GrappleSight LancedFree(PartId part)
    {
        var slag = DataFile.Load<ToolTunables>("tools.json").Cutter.LanceSlag;
        var cut = Hauler.JointsOf(part)
            .Aggregate(Hauler, (graph, joint) => Severing.Sever(graph, joint.Id, slag).Graph);
        return GrappleSight.Of(cut, new GrappleTarget(part, Vector3.Zero, 1), Grapple);
    }
}
