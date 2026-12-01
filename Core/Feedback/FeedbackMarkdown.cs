using WriteOff.Core.Readouts;

namespace WriteOff.Core.Feedback;

/// <summary>Writes a feedback report as Markdown with LF line ends, the same on every machine.</summary>
public static class FeedbackMarkdown
{
    /// <summary>The player's words under a heading, then the context the report was taken in.</summary>
    public static string Render(FeedbackReport report) => string.Join("\n", Words(report), Context(report));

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
        ]);
    }

    private static string Lines(IEnumerable<string> lines) => string.Concat(lines.Select(line => line + "\n"));
}
