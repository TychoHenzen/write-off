using WriteOff.Core.Materials;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Generation;

/// <summary>The lid of a junction box: a plate <c>Depth</c> metres deep, over the box's whole underside.</summary>
public sealed record LidTunables
{
    public required float Depth { get; init; }

    public required IReadOnlyList<MaterialMass> Materials { get; init; }

    internal IEnumerable<string> Problems(string name) =>
        TuningChecks.Positive($"{name}.depth", Depth).Concat(MaterialChecks.Of(name, Materials));
}
