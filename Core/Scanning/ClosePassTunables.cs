using System.Numerics;
using WriteOff.Core.Tuning;

namespace WriteOff.Core.Scanning;

/// <summary>How near the close pass has to fly and how closely it reads, read from <c>Data/scanning.json</c>.</summary>
public sealed record ClosePassTunables
{
    private const string Name = "close_pass";

    /// <summary>How near the wreck's middle the shuttle has to be for the pass to read it, in metres.</summary>
    public required float Reach { get; init; }

    /// <summary>How closely the pass reads each material's share, in percent.</summary>
    public required ReadingTunables Material { get; init; }

    /// <summary>How closely the pass reads how many rooms seal and how many hold air.</summary>
    public required ReadingTunables Rooms { get; init; }

    /// <summary>How closely the pass reads how many hazards of each kind the wreck holds.</summary>
    public required ReadingTunables Hazards { get; init; }

    /// <summary>Whether a shuttle at <paramref name="shuttle"/> is near enough the wreck's middle to read it.</summary>
    public bool Reaches(Vector3 shuttle, Vector3 wreck) => Vector3.Distance(shuttle, wreck) <= Reach;

    internal IEnumerable<string> Problems() =>
        TuningChecks.Positive($"{Name}.reach", Reach)
            .Concat(Material.Problems($"{Name}.material"))
            .Concat(Rooms.Problems($"{Name}.rooms"))
            .Concat(Hazards.Problems($"{Name}.hazards"));
}
