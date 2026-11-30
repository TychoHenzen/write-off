using System.Globalization;
using System.Text.Json;
using WriteOff.Core.Materials;

namespace WriteOff.Core.Readouts;

/// <summary>How the readouts word things: enum names, counts, grades, and numbers the same on every machine.</summary>
public static class Wording
{
    /// <summary>
    /// An enum value as the interface writes it, in lower case words: <c>LightAlloy</c> is light alloy.
    /// </summary>
    public static string Words(Enum value) =>
        JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString()).Replace('_', ' ');

    /// <summary><paramref name="text"/> with its first letter in upper case: parts rack is Parts rack.</summary>
    public static string Capitalised(string text) => string.Concat(text[..1].ToUpperInvariant(), text[1..]);

    /// <summary>A count and its noun, which is plural unless the count is one: 1 piece, 3 pieces.</summary>
    public static string Counted(int count, string noun) =>
        Invariant($"{count} {noun}{(count == 1 ? string.Empty : "s")}");

    /// <summary>What a grade pays as: grade B, or mixed scrap below C.</summary>
    public static string Of(Grade grade) => grade == Grade.MixedScrap ? Words(grade) : $"grade {grade}";

    /// <summary>Formats numbers the same on every machine: 0.5, never 0,5.</summary>
    public static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
