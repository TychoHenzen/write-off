namespace WriteOff.Core.Shuttle;

/// <summary>The shuttle's reaction mass, a living cost of every trip into the ring.</summary>
public sealed class ShuttleFuel(ShuttleTunables tunables)
{
    /// <summary>The reaction mass a trip burns, in kg.</summary>
    /// <param name="distance">How far the trip flies, in metres.</param>
    /// <param name="towedMass">The mass of the wreck in tow, in kg, or 0 with nothing in tow.</param>
    public double Burn(float distance, float towedMass) =>
        distance * (tunables.FuelPerMetre + (towedMass * (double)tunables.FuelPerTowedKgMetre));
}
