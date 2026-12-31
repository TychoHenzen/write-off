using WriteOff.Core.Materials;
using WriteOff.Core.Readouts;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Tools;

/// <summary>
/// The tool panel's text: the tool that is out, its work on what is in the crosshair, and the piece there.
/// </summary>
public static class ToolReadout
{
    /// <summary>
    /// One line each for the tool, the work, the warning when the joint in the crosshair is live, the piece, the
    /// fluids it holds, what the aimed part is worth, or whose remains it is, what the registry says of its serial,
    /// and the photo or manifest it carries. A line with nothing to show is left out.
    /// </summary>
    public static string Of(ToolHand hand, PanelTerms terms)
    {
        var piece = Aimed(hand);
        var part = AimedPart(hand);
        string[] lines =
        [
            Tool(hand.Selection), Work(hand), Invalid(hand), Live(hand, piece),
            Piece(piece, terms.Grades), Holds(piece),
            PartLine.Of(part, terms), Registered(part), Shown(part),
        ];
        return string.Join('\n', lines.Where(line => line.Length > 0));
    }

    // What the registry says about the serial the aimed part carries, read as the crosshair rests there.
    private static string Registered(Part? part) =>
        part is { Registry.Length: > 0 } ? $"Registry: {part.Registry}" : string.Empty;

    // A photo or a manifest has no screen, so the panel says it. A log terminal shows its own words on its screen.
    private static string Shown(Part? part) =>
        part is { Evidence.Count: > 0, Signs.Count: 0 } ? string.Join('\n', part.Evidence) : string.Empty;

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

    private static string Invalid(ToolHand hand) => hand is { Aimed: not null, Job: null }
        ? hand.Selection.Tool switch
        {
            ToolKind.Driver => "Driver: aim at a joint",
            ToolKind.Cutter => "Cutter: no cut at this point",
            ToolKind.DrainKit => "Drain kit: nothing to drain",
            _ => string.Empty,
        }
        : string.Empty;

    private static Piece? Aimed(ToolHand hand) =>
        hand.Selection.Tool == ToolKind.Grapple ? hand.Grapple.Sight?.Piece : hand.Aimed?.Piece;

    // With the grapple out the joint tools see nothing, so its own sight names the part in the crosshair.
    private static Part? AimedPart(ToolHand hand) =>
        hand.Selection.Tool == ToolKind.Grapple
            ? hand.Grapple.Sight is { } sight ? sight.Piece.Parts.First(part => part.Id == sight.Target.Part) : null
            : hand.Aimed?.Part;

    private static string Effort(ToolJob? job, WorkProgress? progress) =>
        progress is not null ? Wording.Invariant($"{progress.Fraction * 100:0}%")
        : job is not null ? Wording.Invariant($"{job.Seconds:0.#} s")
        : "needs the cutter";

    // Only the lance leaves slag, and it lowers the grade, so the panel says so before the cut is made.
    private static string Slag(ToolJob? job) =>
        job is { Slag: > 0 } ? Wording.Invariant($", leaves {job.Slag:0} kg slag") : string.Empty;

    // What cutting the joint in the crosshair would set off, read from the two parts it holds.
    private static string Live(ToolHand hand, Piece? piece) =>
        hand is { Job: not null, Target: { } joint } && piece is not null
            ? LiveCut.Of([.. piece.Parts.Where(part => joint.Holds(part.Id))]).Warning
            : string.Empty;

    private static string Piece(Piece? piece, GradeScale grades)
    {
        if (piece is null)
        {
            return string.Empty;
        }

        var assay = piece.Assay;
        var purity = assay.Purity(assay.Main);
        var grade = grades.GradeOf(purity);
        return Wording.Invariant($"{piece.Mass:0} kg, {assay.Main.Name} {purity * 100:0.#}%, {Wording.Of(grade)}");
    }

    // The fluids of the whole piece, added up for each fluid, most first, so the line stays short on a whole ship.
    private static string Holds(Piece? piece)
    {
        var held = (piece?.Fluids ?? [])
            .GroupBy(entry => entry.FluidId)
            .Select(group => (Id: group.Key, Mass: group.Sum(entry => entry.Mass)))
            .OrderByDescending(fluid => fluid.Mass)
            .ThenBy(fluid => fluid.Id, StringComparer.Ordinal)
            .Select(fluid => Wording.Invariant($"{fluid.Mass:0} kg {new Fluid(fluid.Id).Name}"))
            .ToList();
        return held.Count == 0 ? string.Empty : $"Holds {string.Join(", ", held)}";
    }
}
