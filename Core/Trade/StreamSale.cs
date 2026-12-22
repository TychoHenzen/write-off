namespace WriteOff.Core.Trade;

/// <summary>The kilograms of one channel the player sold to the Tender in one call, and the day of that call.</summary>
public readonly record struct StreamSale(string Channel, int Day, double Kilograms);
