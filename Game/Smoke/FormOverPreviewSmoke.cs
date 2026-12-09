using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that nothing under the open feedback form takes input: B opens no preview over play and closes
/// none under the form, and a click beside the form picks no card. Closing the form gives back what it found.
/// </summary>
public partial class FormOverPreviewSmoke : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        SmokeGui.SizeWindow(GetTree());
        await BIsDeadOverPlay();
        await NothingReachesThePreview();
        SmokeChecks.Pass(this);
    }

    private async Task BIsDeadOverPlay()
    {
        await TapBUnderTheForm();
        ExpectScreen("preview False, paused True", "B under the form over play");
        await SmokeGui.Click(GetTree(), Bay.Feedback.Cancel);
        ExpectScreen("preview False, paused False", "closing the form over play");
    }

    private async Task NothingReachesThePreview()
    {
        await SmokeChecks.Tap(GetTree(), UiActions.BatchPreview);
        await TapBUnderTheForm();
        ExpectScreen("preview True, paused True", "B under the form over the preview");

        // The first card lies beside the form, where only the form's shield can stop the click.
        await SmokeGui.Click(GetTree(), Bay.Batch.Ships[0]);
        ExpectScreen("preview True, paused True", "a click on a card beside the form");
        await SmokeGui.Click(GetTree(), Bay.Feedback.Cancel);
        ExpectScreen("preview True, paused True", "closing the form over the preview");
        SmokeChecks.ExpectEqual(Bay.Batch.Ships[0].HasFocus(), true, "whether the first card has its focus back");

        // The same click picks the card once the form is gone, so it did land on the card above.
        await SmokeGui.Click(GetTree(), Bay.Batch.Ships[0]);
        ExpectScreen("preview False, paused False", "a click on the card with no form over it");
    }

    // Send on a blank form keeps the form open with the focus on a button, which lets the B key through.
    private async Task TapBUnderTheForm()
    {
        await SmokeChecks.Tap(GetTree(), UiActions.SendFeedback);
        await SmokeGui.Click(GetTree(), Bay.Feedback.Send);
        SmokeChecks.ExpectEqual(Bay.Feedback.Send.HasFocus(), true, "whether Send has the focus");
        await SmokeChecks.Tap(GetTree(), UiActions.BatchPreview);
    }

    private void ExpectScreen(string expected, string after) => SmokeChecks.ExpectEqual(
        $"preview {Bay.Batch.Visible}, paused {GetTree().Paused}", expected, $"the screen after {after}");
}
