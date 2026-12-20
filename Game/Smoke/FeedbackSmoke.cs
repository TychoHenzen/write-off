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
/// a failed save keeps the words, Send saves a report holding the words, the context, the bay and the log and says
/// that no GitHub issue was filed and why, a second report's notice outlasts the first one's, and the notice shows
/// only the newest report's result. It clicks the buttons and types the words, as a player does, and files with a
/// gh that has no login.
/// </summary>
public partial class FeedbackSmoke : Node
{
    private const string Root = "user://smoke-feedback";
    private const string Unwritable = "user://smoke-feedback-missing/feedback";
    private const string Blank = " \n";
    private const string FormOpen = "form True, paused True";
    private const string FormClosed = "form False, paused False";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        var tunables = DataFiles.Load<FeedbackTunables>("feedback.json");
        var writable = tunables with { Folder = Root, NoticeSeconds = FeedbackSaves.NoticeSeconds };
        FeedbackFolders.Clear(Root);
        GitHubCliChecks.Expect();
        Bay.Feedback.Configure(writable, Bay, FeedbackSaves.GitHub);
        await CancelSavesNothing(tree);
        await FeedbackOrder.Expect(tree, Bay);
        await RefusesBlankWords(tree);
        await KeepsWordsWhenSaveFails(tree, writable);
        await SavesOnRetry(tree);
        await FeedbackSaves.SecondNoticeOutlastsTheFirst(tree, Bay.Feedback, Root);
        await NoticeOrder.Expect(tree, Bay.Feedback.Notice, FeedbackSaves.NoticeSeconds);
        FeedbackScreenshotSaves.Expect(Bay, writable);
        FeedbackFolders.Clear(Root);
        SmokeChecks.Pass(this);
    }

    private static string Shown(FeedbackForm form, SceneTree tree) =>
        $"form {form.Shield.Visible}, paused {tree.Paused}";

    private async Task CancelSavesNothing(SceneTree tree)
    {
        await SmokeChecks.Tap(tree, UiActions.SendFeedback);
        SmokeChecks.ExpectEqual(Shown(Bay.Feedback, tree), FormOpen, "what the feedback key shows");
        await SmokeGui.Click(tree, Bay.Feedback.Cancel);
        SmokeChecks.ExpectEqual(Shown(Bay.Feedback, tree), FormClosed, "what Cancel leaves");
        SmokeChecks.ExpectEqual(DirAccess.DirExistsAbsolute(Root), false, "whether Cancel made a report folder");
    }

    private async Task RefusesBlankWords(SceneTree tree)
    {
        var form = Bay.Feedback;
        await SmokeChecks.Tap(tree, UiActions.SendFeedback);
        await SmokeGui.Type(tree, Blank);
        SmokeChecks.ExpectEqual(form.Entry.Text, Blank, "the blank words typed");
        await SmokeGui.Click(tree, form.Send);
        SmokeChecks.ExpectEqual(Shown(form, tree), FormOpen, "what Send with blank words leaves");
        SmokeChecks.ExpectEqual(form.Status.Text, "Write what happened first.", "the blank words status");
        SmokeChecks.ExpectEqual(DirAccess.DirExistsAbsolute(Root), false, "whether a blank Send saved a folder");
        await SmokeGui.Click(tree, form.Cancel);
    }

    private async Task KeepsWordsWhenSaveFails(SceneTree tree, FeedbackTunables writable)
    {
        var form = Bay.Feedback;
        form.Configure(writable with { Folder = Unwritable }, Bay, FeedbackSaves.GitHub);
        await SmokeChecks.Tap(tree, UiActions.SendFeedback);
        await SmokeGui.Type(tree, FeedbackSaves.Words);
        await SmokeGui.Click(tree, form.Send);
        SmokeChecks.ExpectEqual(Shown(form, tree), FormOpen, "what a failed save leaves");
        SmokeChecks.ExpectEqual(form.Entry.Text, FeedbackSaves.Words, "the words after a failed save");
        var named = form.Status.Text.StartsWith($"Could not save to {Unwritable}/", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(named, true, $"whether the failed save status, {form.Status.Text}, names the folder");
        var made = DirAccess.DirExistsAbsolute("user://smoke-feedback-missing");
        SmokeChecks.ExpectEqual(made, false, "whether a failed save made the missing parent folder");
        form.Configure(writable, Bay, FeedbackSaves.GitHub);
    }

    private async Task SavesOnRetry(SceneTree tree)
    {
        GD.Print(FeedbackSaves.Marker);
        await SmokeGui.Click(tree, Bay.Feedback.Send);
        SmokeChecks.ExpectEqual(Shown(Bay.Feedback, tree), FormClosed, "what a saved report leaves");
        await FeedbackSaves.ExpectReport(tree, Bay.Feedback, Root);
        NoticePlacement.Expect(Bay);
    }
}
