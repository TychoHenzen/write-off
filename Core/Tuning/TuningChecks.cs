using System.Globalization;
using System.Numerics;

namespace WriteOff.Core.Tuning;

/// <summary>Range checks that <see cref="ITunables.Problems"/> implementations compose.</summary>
public static class TuningChecks
{
    /// <summary>A problem when <paramref name="value"/> is not above zero. NaN is a problem too.</summary>
    public static IEnumerable<string> Positive(string name, double value)
    {
        if (!(value > 0))
        {
            yield return string.Create(CultureInfo.InvariantCulture, $"{name} must be above 0, was {value}");
        }
    }

    /// <summary>A problem for each component of <paramref name="value"/> that is not above zero.</summary>
    public static IEnumerable<string> Positive(string name, Vector3 value) =>
        Positive($"{name}.x", value.X).Concat(Positive($"{name}.y", value.Y)).Concat(Positive($"{name}.z", value.Z));
}
