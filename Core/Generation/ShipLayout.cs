namespace WriteOff.Core.Generation;

/// <summary>
/// The arrangement a seed gives a ship: its length, its modules along the spine, front to back, and the pods beside
/// them.
/// </summary>
internal sealed record ShipLayout
{
    public required float Length { get; init; }

    public required IReadOnlyList<ShipModule> Modules { get; init; }

    public required IReadOnlyList<SideModule> Pods { get; init; }
}
