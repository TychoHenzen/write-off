using System.Globalization;
using System.Text.Json;
using WriteOff.Core.Materials;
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

    /// <summary>
    /// An enum value as the interface writes it, in lower case words: <c>LightAlloy</c> is light alloy.
    /// </summary>
    public static string Words(Enum value) =>
        JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString()).Replace('_', ' ');

    private static string Tool(ToolSelection selection)
    {
        var name = Words(selection.Tool);
        var tool = string.Concat(name[..1].ToUpperInvariant(), name[1..]);
        return selection.Tool == ToolKind.Cutter ? $"{tool}, {Words(selection.Mode)}" : tool;
    }

    private static string Work(ToolHand hand) =>
        hand.Selection.Tool == ToolKind.Grapple ? GrappleReadout.Of(hand.Grapple)
        : hand.Target is not null ? $"{hand.Target.Kind}: {Effort(hand.Job, hand.Progress)}"
        : hand.Job is not null ? $"{(hand.Job is DrainJob ? "Drain" : "Slice")}: {Effort(hand.Job, hand.Progress)}"
        : string.Empty;

    private static Piece? Aimed(ToolHand hand) =>
        hand.Selection.Tool == ToolKind.Grapple ? hand.Grapple.Sight?.Piece : hand.AimedPiece;

    private static string Effort(ToolJob? job, WorkProgress? progress) =>
        progress is not null ? Invariant($"{progress.Fraction * 100:0}%")
        : job is not null ? Invariant($"{job.Seconds:0.#} s")
        : "needs the cutter";

    private static string Piece(Piece? piece, GradeScale grades)
    {
        if (piece is null)
        {
            return string.Empty;
        }

        var assay = piece.Assay;
        var purity = assay.Purity(assay.Main);
        var grade = grades.GradeOf(purity);
        var named = grade == Grade.MixedScrap ? Words(grade) : $"grade {grade}";
        var held = piece.Fluids.Select(entry => Invariant($", holds {entry.Mass:0} kg {entry.Fluid.Name}"));
        return Invariant($"{piece.Mass:0} kg, {assay.Main.Name} {purity * 100:0.#}%, {named}{string.Concat(held)}");
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
