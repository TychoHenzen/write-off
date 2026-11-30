using System.Numerics;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class JobPickerTests
{
    [Fact]
    public static void Pick_GrappleOnABolt_NoTargetAndNoJob()
    {
        var picker = new JobPicker(ToolNumbers.Set);
        var onTheBolt = new Aim(new PartId("b-bracket"), new Vector3(0, 0.65f, 0), Vector3.UnitX);
        var grapple = ToolSelection.Start with { Tool = ToolKind.Grapple };

        var (target, job) = picker.Pick(ShipFiles.Chain, onTheBolt, grapple);

        Assert.Null(target);
        Assert.Null(job);
    }
}
