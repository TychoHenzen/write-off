using System.Globalization;
using System.Numerics;

namespace WriteOff.Core.Tuning;

/// <summary>Range checks that <see cref="ITunables.Problems"/> implementations compose.</summary>
public static class TuningChecks
{
    /// <summary>A problem when <paramref name="value"/> is not above zero. NaN is a problem too.</summary>
    public static IEnumerable<string> Positive(string name, double value) => Above(name, value, 0);

    /// <summary>
    /// A problem when <paramref name="value"/> is not above <paramref name="floor"/>. NaN is a problem too.
    /// </summary>
    public static IEnumerable<string> Above(string name, double value, double floor)
    {
        if (!(value > floor))
        {
            yield return string.Create(CultureInfo.InvariantCulture, $"{name} must be above {floor}, was {value}");
        }
    }

    /// <summary>A problem for each key that <paramref name="keys"/> holds more than once, in first-use order.</summary>
    public static IEnumerable<string> Repeated<T>(string name, IEnumerable<T> keys) =>
        keys.GroupBy(key => key).Where(group => group.Count() > 1)
            .Select(group => $"{name} lists {group.Key} more than once");

    /// <summary>A problem for each component of <paramref name="value"/> that is not above zero.</summary>
    public static IEnumerable<string> Positive(string name, Vector3 value) =>
        Positive($"{name}.x", value.X).Concat(Positive($"{name}.y", value.Y)).Concat(Positive($"{name}.z", value.Z));
}
