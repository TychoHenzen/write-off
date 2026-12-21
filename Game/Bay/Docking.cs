using WriteOff.Core.Feedback;
using WriteOff.Core.Ships;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Bay;

/// <summary>
/// A ship built and ready to show in the berth: what the jaws hold once a docking arrives. A wreck's docking is built
/// when the jaws lock on, and shown when the wreck has been drawn in.
/// </summary>
public sealed record Docking
{
    /// <summary>The seed the docking after this one starts from, once this one is in.</summary>
    public required int Seed { get; init; }

    public required ShipDefinition Ship { get; init; }

    /// <summary>The file of a hand-built ship, or empty for a generated hauler.</summary>
    public string File { get; init; } = "";

    /// <summary>How a feedback report names the ship, and the seed it was generated from when it was.</summary>
    public required DockedShip Named { get; init; }

    /// <summary>What the validation pass found on the ship, or empty for a hand-built one.</summary>
    public required string Readout { get; init; }

    public required StructureGraph Graph { get; init; }

    /// <summary>The crushed parts the towed body showed, shown again on the hull. None for a ship not towed.</summary>
    public CrushedLook? Crush { get; init; }
}
