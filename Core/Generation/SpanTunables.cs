using System.Globalization;

namespace WriteOff.Core.Generation;

/// <summary>A span of values that a seed draws one from, such as the ages of the ships of one era.</summary>
public sealed record SpanTunables
{
    public required float From { get; init; }

    public required float To { get; init; }

    /// <summary>The value <paramref name="share"/>, from 0 to 1, of the way from <see cref="From"/> up.</summary>
    internal float At(float share) => From + ((To - From) * share);

    internal IEnumerable<string> Problems(string name) =>
        From >= 0 && To >= From
            ? []
            : [string.Create(CultureInfo.InvariantCulture, $"{name} must run up from 0 or more, was {From} to {To}")];
}
