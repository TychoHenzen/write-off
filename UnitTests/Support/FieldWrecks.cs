using WriteOff.Core.Field;
using WriteOff.Core.Sorting;
namespace WriteOff.UnitTests.Support;
/// <summary>The real field file, with the pricing the strip uses and the generated haulers to strip.</summary>
internal static class FieldWrecks
{
    public static readonly FieldTunables Field = DataFile.Load<FieldTunables>("field.json");

    private static readonly StripPricing Pricing = new(
        Hauled.Tunables.Value,
        DataFile.Load<SortingRules>("sorting.json").Grades);

    /// <summary>The valuable parts of the hauler of <paramref name="seed"/>. An odd seed is too big to tow.</summary>
    public static FieldStrip Of(int seed) => FieldStrip.Of(Hauled.Definition(seed), Pricing, Field);

    /// <summary>The seconds a hold of the strip control takes to cut one part.</summary>
    public static double CutSeconds => Field.CutSeconds;
}
