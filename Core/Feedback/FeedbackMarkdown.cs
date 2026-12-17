using System.Numerics;
using WriteOff.Core.Readouts;

namespace WriteOff.Core.Feedback;

/// <summary>Writes a feedback report as Markdown with LF line ends, the same on every machine.</summary>
public static class FeedbackMarkdown
{
    private const string Fence = "```";

    /// <summary>
    /// The player's words under a heading, then the context the report was taken in, then the bay, then the newest
    /// lines of the log.
    /// </summary>
    public static string Render(FeedbackReport report) =>
        string.Join("\n", Words(report), Context(report), Bay(report.Scene), Log(report.Log));

    private static string Words(FeedbackReport report) =>
        Lines(
        [
            $"# Feedback {report.Scene.FolderName}",
            string.Empty,
            "## What the player wrote",
            string.Empty,
            report.Text.Trim(),
        ]);

    private static string Context(FeedbackReport report)
    {
        var taken = report.Scene.Taken.UtcDateTime;
        var machine = report.Scene.Machine;
        return Lines(
        [
            "## Context",
            string.Empty,
            Wording.Invariant($"- Taken: {taken:yyyy-MM-dd HH:mm:ss} UTC"),
            $"- Engine: {machine.Engine}",
            $"- OS: {machine.Os}",
            $"- Renderer: {machine.Renderer}",
            Wording.Invariant($"- Viewport: {machine.Width} x {machine.Height} px"),
            Wording.Invariant($"- Frame rate: {machine.FramesPerSecond:0.#} fps"),
            $"- Screenshot: {Screenshot(report)}",
        ]);
    }

    private static string Screenshot(FeedbackReport report) =>
        report.HasScreenshot ? FeedbackReport.ScreenshotFile : "none, the renderer gave no image";

    private static string Bay(FeedbackScene scene)
    {
        var player = scene.Player;
        var ship = scene.Ship;
        return Lines(
        [
            "## Bay",
            string.Empty,
            $"- Player position: {Vector(player.Position)} m",
            $"- Player velocity: {Vector(player.Velocity)} m/s",
            $"- Player facing: {Vector(player.Facing)}",
            $"- Docked ship: {Named(ship.Docked)}",
            $"- Ship: {Wording.Counted(ship.Parts, "part")}, {Wording.Counted(ship.Joints, "joint")}",
            Wording.Invariant($"- Free pieces: {ship.FreePieces}, {ship.AwakePieces} awake, cap {ship.AwakeCap}"),
            string.Empty,
            "Tool panel:",
            string.Empty,
            .. Fenced([player.Tool]),
        ]);
    }

    private static string Named(DockedShip? docked) =>
        docked switch
        {
            null => "none",
            { Seed: { } seed } => Wording.Invariant($"{docked.Name}, seed {seed}"),
            _ => $"{docked.Name}, no seed",
        };

    private static string Log(IReadOnlyList<string> log) =>
        Lines(["## Recent log", string.Empty, .. log.Count == 0 ? ["No log lines."] : Fenced(log)]);

    private static IEnumerable<string> Fenced(IEnumerable<string> lines) => [Fence + "text", .. lines, Fence];

    private static string Vector(Vector3 value) =>
        Wording.Invariant($"({value.X:0.00}, {value.Y:0.00}, {value.Z:0.00})");

    private static string Lines(IEnumerable<string> lines) => string.Concat(lines.Select(line => line + "\n"));
}
