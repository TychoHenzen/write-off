using WriteOff.Core.Tools;

namespace WriteOff.UnitTests.Support;

/// <summary>Tool numbers for tests, the same shape as <c>Data/tools.json</c> but fixed here.</summary>
internal static class ToolNumbers
{
    public static ToolTunables Set { get; } = new()
    {
        Reach = 3,
        PickRadius = 0.5f,
        Driver = new JointSeconds { Bolt = 1.5f, Clip = 0.5f },
        Cutter = new CutterTunables
        {
            Precision = new JointSeconds { Weld = 6, Bolt = 4, Clip = 3 },
            Lance = new JointSeconds { Weld = 2, Bolt = 1.5f, Clip = 1 },
            LanceSlag = 4,
            Slice = new SliceTunables { Precision = 2, Lance = 0.75f, MinArea = 0.05 },
        },
    };
}
