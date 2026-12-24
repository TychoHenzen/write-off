using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// The tool panel's line on the aimed part: what it is worth, or for a crew member's remains whose they are, because
/// remains are never sold as a part.
/// </summary>
internal static class PartLine
{
    public static string Of(Part? part, PanelTerms terms) => part switch
    {
        null => string.Empty,
        _ when Remains.Is(part) => Crew(part),
        _ => terms.Values.Line(part),
    };

    private static string Crew(Part remains) =>
        Remains.NameOf(remains) is { } name
            ? $"Crew remains: {name}, named by the tape on the sleeve"
            : "Crew remains: no name tape matches the ship's crew roster";
}
