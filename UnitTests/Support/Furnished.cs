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
    /// The things in one room of <paramref name="ship"/>, the port side first and each side from front to back, each as
    /// its look, how far to starboard it stands and its size. It stays the same however far each thing moves along the
    /// room, since things in line with one another keep their order.
    /// </summary>
    public static string Arrangement(ShipDefinition ship, string room) => string.Join(
        ";",
        ship.Parts.Where(part => Is(part) && Room(part) == room)
            .OrderBy(part => Math.Sign(part.Center.X))
            .ThenBy(part => part.Center.Z)
            .Select(part => $"{part.Look}@{part.Center.X:0.00}/{part.Size}"));

    [GeneratedRegex(@"^(?<room>[a-z]+\d+)-(?<look>[a-z-]+)-\d+$", RegexOptions.CultureInvariant)]
    private static partial Regex Named();
}
