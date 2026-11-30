using System.Globalization;
using System.Text.Json;
using WriteOff.Core.Materials;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// The tool panel's text: the tool that is out, the work on the joint in the crosshair, and its piece.
/// </summary>
public static class ToolReadout
{
    /// <summary>One line each for the tool, the joint and the piece. A line with nothing to show is left out.</summary>
    public static string Of(ToolHand hand, GradeScale grades)
    {
        string[] lines = [Tool(hand.Selection), Work(hand), Piece(hand.AimedPiece, grades)];
        return string.Join('\n', lines.Where(line => line.Length > 0));
    }

    /// <summary>
    /// An enum value as the interface writes it, in lower case words: <c>LightAlloy</c> is light alloy.
    /// </summary>
    public static string Words(Enum value) =>
        JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString()).Replace('_', ' ');

    private static string Tool(ToolSelection selection) =>
        selection.Tool == ToolKind.Driver ? "Driver" : $"Cutter, {Words(selection.Mode)}";

    private static string Work(ToolHand hand) =>
        hand.Target is null ? string.Empty : $"{hand.Target.Kind}: {Effort(hand.Job, hand.Progress)}";

    private static string Effort(SeverJob? job, WorkProgress? progress) =>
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
        return Invariant($"{piece.Mass:0} kg, {Words(assay.Main)} {purity * 100:0.#}%, {named}");
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
