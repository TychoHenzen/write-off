using System.Numerics;
using WriteOff.Core.Feedback;

namespace WriteOff.UnitTests.Support;

/// <summary>A feedback report taken at a fixed time, machine and bay, so its Markdown is easy to check.</summary>
internal static class Reports
{
    /// <summary>Taken at 15:30:12.345 at UTC+2 on 1 December 2026, which is 13:30:12.345 UTC.</summary>
    public static FeedbackScene Scene() =>
        new FeedbackScene
        {
            Taken = new DateTimeOffset(2026, 12, 1, 15, 30, 12, 345, TimeSpan.FromHours(2)),
            Machine = new MachineInfo
            {
                Engine = "4.7.1.stable.mono",
                Os = "Windows 11",
                Renderer = "Test GPU (d3d12)",
                Width = 1152,
                Height = 648,
                FramesPerSecond = 59.94,
            },
            Player = new PlayerState
            {
                Position = new Vector3(1, 2.5f, -3),
                Velocity = new Vector3(0, 0.25f, 0),
                Facing = new Vector3(0, 0, -1),
                Tool = "Cutter, precision\nWeld: 40%",
            },
            Ship = new ShipState { Parts = 120, Joints = 1, FreePieces = 12, AwakePieces = 3, AwakeCap = 200 },
        };

    /// <summary>
    /// A report whose words carry blank space around them, which the Markdown trims, with a screenshot and two log
    /// lines.
    /// </summary>
    public static FeedbackReport Report() =>
        new FeedbackReport
        {
            Text = "  The cutter stalled.\n",
            Scene = Scene(),
            HasScreenshot = true,
            Log = ["first", "second"],
        };
}
