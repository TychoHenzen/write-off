using WriteOff.Core.Generation;
using WriteOff.Core.Materials;
namespace WriteOff.Core.Field;
/// <summary>What ranks and grades the parts cut in the field: the generator's prices and the grade scale.</summary>
public sealed record StripPricing(ValueTunables Prices, GradeScale Grades);
