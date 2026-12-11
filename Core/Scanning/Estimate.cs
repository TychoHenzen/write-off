namespace WriteOff.Core.Scanning;

/// <summary>A scan reading: the range the scanner says the true value lies in.</summary>
public readonly record struct Estimate(double Low, double High);
