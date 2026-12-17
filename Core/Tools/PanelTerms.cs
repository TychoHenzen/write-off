using WriteOff.Core.Materials;
using WriteOff.Core.Sorting;

namespace WriteOff.Core.Tools;

/// <summary>What the tool panel reads besides the tool hand: how a piece is graded, and what a part is worth.</summary>
/// <param name="Grades">The lowest purity each grade accepts.</param>
/// <param name="Values">What a part pays as scrap and whole.</param>
public sealed record PanelTerms(GradeScale Grades, PartValues Values);
