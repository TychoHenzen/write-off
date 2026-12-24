using System.Numerics;
using WriteOff.Core.Ships;

namespace WriteOff.UnitTests.Support;

/// <summary>Crew remains for the recovery bay tests: a suit with a roster, a tape and a handling history.</summary>
internal static class Suits
{
    /// <summary>The names on the roster every suit of these tests carries.</summary>
    public static readonly IReadOnlyList<string> Roster = ["Marit Solheim", "Tomas Brandl"];

    /// <summary>A suit lying alone: tape <paramref name="tape"/>, or none when it is null.</summary>
    public static Piece Alone(string id, string? tape) => new([Part(id, tape)]);

    /// <summary>A suit that took a hard knock, which wore it down to 80%.</summary>
    public static Piece Struck(string id, string? tape) => new([Part(id, tape) with { Condition = 0.8 }]);

    /// <summary>A suit the lance cut free, which left slag on it.</summary>
    public static Piece Cut(string id, string? tape) => new([Part(id, tape) with { Slag = 0.5 }]);

    /// <summary>A suit that was struck and cut.</summary>
    public static Piece StruckAndCut(string id, string? tape) =>
        new([Part(id, tape) with { Condition = 0.8, Slag = 0.5 }]);

    public static Part Part(string id, string? tape) => Drops.Part(id, 20, 0) with
    {
        Look = Remains.Look,
        Roster = Roster,
        Signs = tape is null ? [] : [new PartSign(tape, Vector3.Zero, SignFacing.Tag)],
    };
}
