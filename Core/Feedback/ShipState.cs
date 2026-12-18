namespace WriteOff.Core.Feedback;

/// <summary>The ship in the bay and its loose pieces when the report was taken: which ship it is, and counts.</summary>
public sealed record ShipState
{
    /// <summary>The ship the jaws held, or null when they held none.</summary>
    public required DockedShip? Docked { get; init; }

    /// <summary>The number of parts left in the ship's structure.</summary>
    public required int Parts { get; init; }

    /// <summary>The number of joints left between those parts.</summary>
    public required int Joints { get; init; }

    /// <summary>The number of pieces the ship has broken into, each its own physics body.</summary>
    public required int FreePieces { get; init; }

    /// <summary>The number of those pieces that were awake in the physics engine.</summary>
    public required int AwakePieces { get; init; }

    /// <summary>The most pieces the physics budget lets stay awake at once.</summary>
    public required int AwakeCap { get; init; }
}
