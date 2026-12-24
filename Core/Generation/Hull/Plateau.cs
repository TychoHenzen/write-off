namespace WriteOff.Core.Generation.Hull;

/// <summary>One module's stretch along the ship, and how far out the skin has to reach on one side of it.</summary>
/// <param name="From">Where the stretch starts along Z, in metres.</param>
/// <param name="To">Where it ends, in metres.</param>
/// <param name="Level">How far out its plating reaches on this side, in metres.</param>
internal readonly record struct Plateau(float From, float To, float Level);
