using System.Linq;
using Godot;
using WriteOff.Core.Saves;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Saves;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The bay as the player sees it: the wreck's cuts, the pieces and where they are, the player and the signs.
/// </summary>
public sealed record BayTold(string Cut, SavedPiece[] Loose, SavedPiece[] Binned, string Signs, int Day)
{
    /// <summary>Each wreck out in the ring, as its seed and the parts crushed.</summary>
    public required string Ring { get; init; }

    /// <summary>The parts still on the wreck in the jaws.</summary>
    public required string Clamped { get; init; }

    public required System.Numerics.Vector3 Player { get; init; }

    public static BayTold Of(BreakingBay bay)
    {
        var saved = BaySaves.Of(bay);
        var binned = bay.Drops.Caught().ToHashSet();
        var caught = saved.Pieces
            .Where(piece => binned.Contains((RigidBody3D)bay.Ship.Bodies.Of(piece.Parts[0])))
            .ToArray();
        var graph = bay.Ship.Graph;
        var cut = string.Concat(graph.Parts.Select(SaveJson.Write).Concat(graph.Joints.Select(SaveJson.Write)));
        var loose = saved.Pieces.Except(caught).ToArray();
        var wrecks = bay.GetNode<SaveDesk>("SaveDesk").Ring.Bodies
            .Select(wreck => $"{wreck.Seed}: {string.Join(' ', wreck.Damage.CrushedParts)}");
        var signs = SaveRuns.Signs(bay);
        return new BayTold(cut, loose, caught, signs, bay.Stores.Today.Number)
        {
            Ring = string.Join("; ", wrecks),
            Clamped = string.Join(' ', saved.Clamped.Select(part => part.ToString()).Order()),
            Player = bay.Player.Position.ToNumerics(),
        };
    }

    /// <summary>
    /// Throws unless <paramref name="other"/> has the same cuts and pieces, each piece and the player within reach.
    /// </summary>
    public void ExpectSameAs(BayTold other, float reach)
    {
        SmokeChecks.ExpectEqual(other.Day, Day, "the day");
        SmokeChecks.ExpectEqual(other.Ring, Ring, "the wrecks in the ring");
        SmokeChecks.ExpectEqual(other.Cut == Cut, true, "whether the wreck has the same parts and joints");
        SmokeChecks.ExpectEqual(other.Clamped, Clamped, "the parts still in the jaws");
        var drift = System.Numerics.Vector3.Distance(other.Player, Player);
        SmokeChecks.ExpectBelow(drift, reach, "how far the player moved");
        ExpectSame(Loose, other.Loose, reach);
        ExpectSame(Binned, other.Binned, reach);
    }

    private static void ExpectSame(SavedPiece[] before, SavedPiece[] after, float reach)
    {
        SmokeChecks.ExpectEqual(Names(after), Names(before), "the parts of each piece");
        foreach (var piece in before)
        {
            var same = after.First(each => each.Parts[0] == piece.Parts[0]);
            var moved = System.Numerics.Vector3.Distance(same.Body.Position, piece.Body.Position);
            SmokeChecks.ExpectBelow(moved, reach, $"how far the piece {piece.Parts[0]} moved");
        }
    }

    private static string Names(SavedPiece[] pieces) =>
        string.Join(", ", pieces.Select(piece => string.Join('+', piece.Parts)).Order());
}
