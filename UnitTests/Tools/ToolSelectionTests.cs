using WriteOff.Core.Tools;
using Xunit;

namespace WriteOff.UnitTests.Tools;

public sealed class ToolSelectionTests
{
    [Fact]
    public static void Start_DriverWithThePrecisionCutterReady() =>
        Assert.Equal(new ToolSelection(ToolKind.Driver, CutterMode.Precision), ToolSelection.Start);

    [Fact]
    public static void After_SelectCutter_CutterInItsLastMode()
    {
        var lance = new ToolSelection(ToolKind.Driver, CutterMode.Lance);

        Assert.Equal(lance with { Tool = ToolKind.Cutter }, lance.After(ToolControls.SelectCutter));
    }

    [Fact]
    public static void After_SelectDrainKit_DrainKitOutAndTheCutterModeKept()
    {
        var lance = new ToolSelection(ToolKind.Cutter, CutterMode.Lance);

        Assert.Equal(lance with { Tool = ToolKind.DrainKit }, lance.After(ToolControls.SelectDrainKit));
    }

    [Fact]
    public static void After_SwitchCutterMode_SelectsTheCutterInTheOtherMode() =>
        Assert.Equal(
            new ToolSelection(ToolKind.Cutter, CutterMode.Lance),
            ToolSelection.Start.After(ToolControls.SwitchCutterMode));

    [Fact]
    public static void After_SwitchTwice_BackToPrecision() =>
        Assert.Equal(
            CutterMode.Precision,
            ToolSelection.Start.After(ToolControls.SwitchCutterMode).After(ToolControls.SwitchCutterMode).Mode);

    [Fact]
    public static void After_SelectDriver_KeepsTheCutterMode()
    {
        var lance = new ToolSelection(ToolKind.Cutter, CutterMode.Lance);

        Assert.Equal(lance with { Tool = ToolKind.Driver }, lance.After(ToolControls.SelectDriver));
    }

    [Fact]
    public static void After_SelectGrapple_KeepsTheCutterMode()
    {
        var lance = new ToolSelection(ToolKind.Cutter, CutterMode.Lance);

        Assert.Equal(lance with { Tool = ToolKind.Grapple }, lance.After(ToolControls.SelectGrapple));
    }

    [Fact]
    public static void After_UseTool_NoChange() =>
        Assert.Same(ToolSelection.Start, ToolSelection.Start.After(ToolControls.UseTool));

    [Fact]
    public static void Actions_EverySelectionAndUse_BoundOnce() =>
        Assert.Equal(ToolControls.Actions.Count, ToolControls.Actions.Distinct().Count());
}
