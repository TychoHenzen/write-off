namespace WriteOff.Core.Sorting;

/// <summary>The tank farm and the strip bench, whose state a survey reads besides the pieces in the boxes.</summary>
/// <param name="Tanks">The tanks the drain kit pumps into, which the tank farm shows.</param>
/// <param name="Bench">The strip bench, which sends clean material to the bins.</param>
public sealed record Stations(TankFarm Tanks, StripBench Bench);
