using WriteOff.Core.Bay;
using WriteOff.Core.Controls;
using WriteOff.Core.Eva;
using WriteOff.Core.Feedback;
using WriteOff.Core.Ships;
using WriteOff.Core.Tools;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Data;

/// <summary>Every shipped data file loads and passes its own checks.</summary>
public sealed class DataFilesTests
{
    [Fact]
    public static void EvaJson_Loads_TopSpeedReachableInUnderTenSeconds()
    {
        var eva = DataFile.Load<EvaTunables>("eva.json");

        Assert.InRange(eva.TopSpeed / eva.ThrustAcceleration, 0, 10);
    }

    [Fact]
    public static void BayJson_Loads_WithSixWalls()
    {
        var bay = DataFile.Load<BayLayout>("bay.json");

        Assert.Equal(6, bay.Walls().Count);
    }

    [Fact]
    public static void StructureJson_Loads_ClearanceUnderTheJointTolerance()
    {
        var structure = DataFile.Load<StructureTunables>("structure.json");

        Assert.True(structure.PartClearance < structure.JointTolerance);
    }

    [Fact]
    public static void ControlsJson_Loads_BindsEveryEvaAndToolAction()
    {
        var controls = DataFile.Load<ControlBindings>("controls.json");

        controls.Require([.. EvaControls.Actions, .. ToolControls.Actions], "controls.json");
    }

    [Fact]
    public static void FeedbackJson_Loads_UnderTheUserFolder()
    {
        var feedback = DataFile.Load<FeedbackTunables>("feedback.json");

        Assert.StartsWith("user://", feedback.Folder, StringComparison.Ordinal);
    }
}
