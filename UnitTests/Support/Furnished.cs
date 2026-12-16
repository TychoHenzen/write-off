using System.Text.RegularExpressions;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>
/// The things room kits stand in a generated hauler's rooms, which are named like <c>quarters2-bunk-0</c>.
/// </summary>
internal static partial class Furnished
{
    public static bool Is(PartDefinition part) =>
        part.Kind == PartKind.Component && Named().Match(part.Id) is { Success: true } name &&
        name.Groups["look"].Value == part.Look;

    /// <summary>The id of the room <paramref name="part"/> stands in, such as <c>quarters2</c>.</summary>
    public static string Room(PartDefinition part) => Named().Match(part.Id).Groups["room"].Value;

    /// <summary>
    /// The things in one room of <paramref name="ship"/> from front to back, each as its look, how far to starboard it
    /// stands and its size, which stays the same when the whole kit slides along the room.
    /// </summary>
    public static string Arrangement(ShipDefinition ship, string room) => string.Join(
        ";",
        ship.Parts.Where(part => Is(part) && Room(part) == room)
            .OrderBy(part => part.Center.Z)
            .ThenBy(part => part.Center.X)
            .Select(part => $"{part.Look}@{part.Center.X:0.00}/{part.Size}"));

    [GeneratedRegex(@"^(?<room>[a-z]+\d+)-(?<look>[a-z-]+)-\d+$", RegexOptions.CultureInvariant)]
    private static partial Regex Named();
}
