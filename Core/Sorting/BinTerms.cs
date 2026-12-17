using WriteOff.Core.Materials;

namespace WriteOff.Core.Sorting;

/// <summary>How a bin's load is graded and what each grade sells for.</summary>
/// <param name="Grades">The lowest purity each grade accepts.</param>
/// <param name="Prices">What a graded load pays.</param>
public sealed record BinTerms(GradeScale Grades, PriceList Prices);
