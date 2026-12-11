using WriteOff.Core.Materials;

namespace WriteOff.Core.Scanning;

/// <summary>How much of a wreck's material mass one material makes up, in percent.</summary>
public readonly record struct MaterialShare(Material Material, double Percent);
