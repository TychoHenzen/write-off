using System.Globalization;
using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>Gives each component of a generated ship the condition its seed rolls, within the file's span.</summary>
internal static class Conditioning
{
    // The rolls of one seed lie in a row of their own, clear of the rows ConditionTunables and HistoryTunables use.
    private const int Row = 2;

    private const int WholePercent = 2;

    private const float OnePercent = 0.01f;

    // ASSUMPTION: only a component rolls a condition, because condition lowers a part value and only a component has
    // one. A crew member's remains keep full condition, because only a knock or a cut lowers it. The roll is kept to
    // a whole percent, the finest the readouts show, so what they show is what is stored.
    public static ShipDefinition Mark(ShipDefinition ship, SpanTunables span, int seed)
    {
        PartDefinition Rolled(PartDefinition part, int number)
        {
            var share = (ValueNoise.At(new Vector3(number, Row, 0), seed) + 1) / 2;
            var kept = Math.Round(span.At(share), WholePercent);
            return part.Kind == PartKind.Component && part.Look != Remains.Look ? part with { Condition = kept } : part;
        }

        return ship with { Parts = [.. ship.Parts.Select(Rolled)] };
    }

    public static IEnumerable<string> Problems(SpanTunables span) =>
        span.Problems("part_condition").Concat(Inside(span));

    // A condition of 0 would make a part worth nothing whole, and one above 1 would make it better than new. A roll
    // under half a percent rounds to 0 in Mark, so the span starts at a whole percent: it also rounds half to even, so
    // a span from 0.005 would still roll 0.
    private static IEnumerable<string> Inside(SpanTunables span) =>
        span.From >= OnePercent && span.To <= 1
            ? []
            : [Invariant($"part_condition must stay from {OnePercent} up to 1, was {span.From} to {span.To}")];

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
