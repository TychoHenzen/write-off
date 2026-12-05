using WriteOff.Core.Materials;

namespace WriteOff.Core.Generation;

/// <summary>The facts that describe a generated ship.</summary>
public sealed record ShipStats
{
    /// <summary>The job the ship was built for.</summary>
    public required ShipRole Role { get; init; }

    /// <summary>The ship's length from bow to stern, in metres.</summary>
    public required float Length { get; init; }

    /// <summary>The company that built the ship.</summary>
    public required ShipMaker Maker { get; init; }

    /// <summary>The period the ship was built in.</summary>
    public required ShipEra Era { get; init; }

    /// <summary>What the ship's frames are made of.</summary>
    public required Material FrameMaterial { get; init; }

    /// <summary>What the ship's plates are made of.</summary>
    public required Material PlateMaterial { get; init; }
}
