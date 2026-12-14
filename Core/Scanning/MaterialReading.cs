using WriteOff.Core.Materials;

namespace WriteOff.Core.Scanning;

/// <summary>What a close pass reads of one material's share of a wreck's material mass, in percent.</summary>
public readonly record struct MaterialReading(Material Material, Estimate Percent);
