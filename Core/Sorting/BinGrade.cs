using WriteOff.Core.Materials;

namespace WriteOff.Core.Sorting;

/// <summary>A bin's purity by mass, from 0 to 1, and the grade that purity earns.</summary>
public readonly record struct BinGrade(double Purity, Grade Grade);
