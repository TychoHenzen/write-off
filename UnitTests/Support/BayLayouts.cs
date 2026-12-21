using WriteOff.Core.Bay;

namespace WriteOff.UnitTests.Support;

/// <summary>Small bay layouts for tests, which never read <c>Data/bay.json</c>.</summary>
internal static class BayLayouts
{
    /// <summary>A bay with no problem: 10 by 6 by 20 m, a capture zone above it and a short corridor.</summary>
    public static BayLayout Small { get; } = new()
    {
        InteriorSize = new(10, 6, 20),
        WallThickness = 1,
        PlayerSpawn = new(0, 0, 5),
        ShipOrigin = new(1, 0, -2),
        CaptureZoneCenter = new(0, 12, -2),
        CaptureZoneSize = new(20, 10, 20),
        Approach = new() { Direction = new(0, 0, -1), Start = 15, Spacing = 5, Pairs = 3, Width = 20 },
    };
}
