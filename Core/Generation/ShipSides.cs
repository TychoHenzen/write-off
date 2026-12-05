namespace WriteOff.Core.Generation;

/// <summary>The two sides of a ship, as the sign of X: -1 port, 1 starboard.</summary>
internal static class ShipSides
{
    public static IReadOnlyList<int> Both { get; } = [-1, 1];

    public static string Name(int side) => side < 0 ? "port" : "starboard";
}
