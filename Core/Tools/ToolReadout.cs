using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// The tool panel's text: the tool that is out, its work on what is in the crosshair, and the piece there.
/// </summary>
public static class ToolReadout
{
    /// <summary>One line each for the tool, the work and the piece. A line with nothing to show is left out.</summary>
    public static string Of(ToolHand hand, GradeScale grades)
    {
        string[] lines = [Tool(hand.Selection), Work(hand), Piece(Aimed(hand), grades)];
        return string.Join('\n', lines.Where(line => line.Length > 0));
    }

    private static string Tool(ToolSelection selection)
    {
        var tool = Wording.Capitalised(Wording.Words(selection.Tool));
        return selection.Tool == ToolKind.Cutter ? $"{tool}, {Wording.Words(selection.Mode)}" : tool;
    }

    private static string Work(ToolHand hand) =>
        hand.Selection.Tool == ToolKind.Grapple ? GrappleReadout.Of(hand.Grapple)
        : hand.Target is not null ? $"{hand.Target.Kind}: {Effort(hand.Job, hand.Progress)}{Slag(hand.Job)}"
        : hand.Job is not null
            ? $"{(hand.Job is DrainJob ? "Drain" : "Slice")}: {Effort(hand.Job, hand.Progress)}{Slag(hand.Job)}"
        : string.Empty;

    private static Piece? Aimed(ToolHand hand) =>
        hand.Selection.Tool == ToolKind.Grapple ? hand.Grapple.Sight?.Piece : hand.AimedPiece;

    private static string Effort(ToolJob? job, WorkProgress? progress) =>
        progress is not null ? Wording.Invariant($"{progress.Fraction * 100:0}%")
        : job is not null ? Wording.Invariant($"{job.Seconds:0.#} s")
        : "needs the cutter";

    // Only the lance leaves slag, and it lowers the grade, so the panel says so before the cut is made.
    private static string Slag(ToolJob? job) =>
        job is { Slag: > 0 } ? Wording.Invariant($", leaves {job.Slag:0} kg slag") : string.Empty;

    private static string Piece(Piece? piece, GradeScale grades)
    {
        if (piece is null)
        {
            return string.Empty;
        }

        var assay = piece.Assay;
        var purity = assay.Purity(assay.Main);
        var grade = grades.GradeOf(purity);
        var held = piece.Fluids.Select(entry => Wording.Invariant($", holds {entry.Mass:0} kg {entry.Fluid.Name}"));
        return Wording.Invariant(
            $"{piece.Mass:0} kg, {assay.Main.Name} {purity * 100:0.#}%, {Wording.Of(grade)}{string.Concat(held)}");
    }
}
