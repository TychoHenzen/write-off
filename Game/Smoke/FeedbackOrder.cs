using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Feedback;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A step of <see cref="FeedbackSmoke"/>: the form takes the scene, and so the report's screenshot, before it is
/// raised. A headless run draws no frame to read, so the step reads the form's own state at the moment it takes it.
/// </summary>
public static class FeedbackOrder
{
    public static async Task Expect(SceneTree tree, BreakingBay bay)
    {
        var form = bay.Feedback;
        var raisedWhenTaken = new List<bool>();
        form.Capturing = taking =>
        {
            raisedWhenTaken.Add(form.Shield.Visible || tree.Paused);
            return FeedbackCapture.Take(taking);
        };
        await SmokeChecks.Tap(tree, UiActions.SendFeedback);
        SmokeChecks.ExpectEqual(raisedWhenTaken.Count, 1, "how many times opening the form took the scene");
        SmokeChecks.ExpectEqual(raisedWhenTaken[0], false, "whether the form was raised when it took the scene");
        SmokeChecks.ExpectEqual(form.Shield.Visible, true, "whether the form is raised once it is open");
        await SmokeGui.Click(tree, form.Cancel);
        form.Capturing = FeedbackCapture.Take;
    }
}
