namespace WriteOff.Core.Generation;

/// <summary>The facts that describe a generated ship.</summary>
/// <param name="Role">The job the ship was built for.</param>
/// <param name="Length">The ship's length from bow to stern, in metres.</param>
public sealed record ShipStats(ShipRole Role, float Length);
