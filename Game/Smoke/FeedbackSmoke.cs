using System;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Feedback;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Feedback;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check: the feedback key pauses play and opens the form, Cancel saves nothing, blank words are refused,
/// a failed save keeps the words, and Send saves a report holding the words, the context, the bay and the log.
/// </summary>
public partial class FeedbackSmoke : Node
{
    private const string Root = "user://smoke-feedback";
    private const string Unwritable = "user://smoke-feedback-missing/feedback";
    private const string Words = "The cutter stalled on the keel weld.";
    private const string Marker = "FeedbackSmoke log marker";
    private const string FormOpen = "form True, paused True";
    private const string FormClosed = "form False, paused False";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        var writable = DataFiles.Load<FeedbackTunables>("feedback.json") with { Folder = Root };
        FeedbackFolders.Clear(Root);
        Bay.Feedback.Configure(writable, Bay);
        await CancelSavesNothing(tree);
        await RefusesBlankWords(tree);
        KeepsWordsWhenSaveFails(writable);
        GD.Print(Marker);
        Press(Bay.Feedback.Send);
        ExpectSaved(tree);
        FeedbackFolders.Clear(Root);
        SmokeChecks.Pass(this);
    }

    private static void Press(BaseButton button) => button.EmitSignal(BaseButton.SignalName.Pressed);

    private static string Shown(FeedbackForm form, SceneTree tree) =>
        $"form {form.Panel.Visible}, paused {tree.Paused}";

    private async Task CancelSavesNothing(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.SendFeedback);
        SmokeChecks.ExpectEqual(Shown(Bay.Feedback, tree), FormOpen, "what the feedback key shows");
        Press(Bay.Feedback.Cancel);
        SmokeChecks.ExpectEqual(Shown(Bay.Feedback, tree), FormClosed, "what Cancel leaves");
        SmokeChecks.ExpectEqual(DirAccess.DirExistsAbsolute(Root), false, "whether Cancel made a report folder");
    }

    private async Task RefusesBlankWords(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.SendFeedback);
        Bay.Feedback.Entry.Text = " \n";
        Press(Bay.Feedback.Send);
        SmokeChecks.ExpectEqual(Shown(Bay.Feedback, tree), FormOpen, "what Send with blank words leaves");
        SmokeChecks.ExpectEqual(Bay.Feedback.Status.Text, "Write what happened first.", "the blank words status");
        SmokeChecks.ExpectEqual(DirAccess.DirExistsAbsolute(Root), false, "whether a blank Send saved a folder");
    }

    private void KeepsWordsWhenSaveFails(FeedbackTunables writable)
    {
        var form = Bay.Feedback;
        form.Configure(writable with { Folder = Unwritable }, Bay);
        form.Entry.Text = Words;
        Press(form.Send);
        SmokeChecks.ExpectEqual(Shown(form, GetTree()), FormOpen, "what a failed save leaves");
        SmokeChecks.ExpectEqual(form.Entry.Text, Words, "the words after a failed save");
        var named = form.Status.Text.StartsWith($"Could not save to {Unwritable}/", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(named, true, $"whether the failed save status, {form.Status.Text}, names the folder");
        var made = DirAccess.DirExistsAbsolute("user://smoke-feedback-missing");
        SmokeChecks.ExpectEqual(made, false, "whether a failed save made the missing parent folder");
        form.Configure(writable, Bay);
    }

    private void ExpectSaved(SceneTree tree)
    {
        var form = Bay.Feedback;
        SmokeChecks.ExpectEqual(Shown(form, tree), FormClosed, "what a saved report leaves");
        var folder = FeedbackFolders.Only(Root);
        var notice = $"Feedback saved to {ProjectSettings.GlobalizePath(folder)}";
        SmokeChecks.ExpectEqual(form.Notice.Text, notice, "the saved notice");
        // Headless, the renderer gives no image, so the report folder holds no screenshot.
        SmokeChecks.ExpectEqual(string.Join(",", DirAccess.GetFilesAt(folder)), "report.md", "the files saved");
        var report = FileAccess.GetFileAsString(folder.PathJoin(FeedbackReport.ReportFile));
        foreach (var part in new[] { Words, "## Context", "## Bay", "- Screenshot: none", "## Recent log", Marker })
        {
            var held = report.Contains(part, StringComparison.Ordinal);
            SmokeChecks.ExpectEqual(held, true, $"whether report.md holds {part}");
        }
    }
}
