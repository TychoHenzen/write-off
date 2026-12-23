namespace WriteOff.Core.Trade;

/// <summary>How far one buyer trusts the player: one point for each clean lot the player has delivered to it.</summary>
/// <param name="Buyer">The buyer's name, such as the Smelter.</param>
/// <param name="Points">The buyer's standing, in points.</param>
public sealed record BuyerStanding(string Buyer, int Points);
