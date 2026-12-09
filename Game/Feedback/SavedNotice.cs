using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Feedback;

namespace WriteOff.Game.Feedback;

/// <summary>
/// The line at the bottom of the screen that tells the player where their feedback went, for a few seconds after it
/// is saved. It is hidden while it has nothing to say, so its dark backing never shows empty.
/// </summary>
public partial class SavedNotice : Label
{
    // One timer for every notice, so a newer notice restarts it rather than being cleared by an older one's.
    // It inherits the form's process mode, so it counts down while play is paused.
    private readonly Timer _clear = new() { OneShot = true };

    // How many notices have been announced. Only the newest writes its result and starts the timer, so an older
    // filing that ends late can neither replace the newest notice nor start a timer that hides it.
    private int _announced;

    public override void _Ready()
    {
        AddChild(_clear);
        _clear.Timeout += Clear;
    }

    /// <summary>
    /// Names the folder a report went to and says that an issue is being filed, then says how the filing went, and
    /// clears the line <paramref name="seconds"/> after that. A newer announcement replaces this one, and then the
    /// result of this filing is not shown.
    /// </summary>
    public async void Announce(string folder, Task<FeedbackFiling> filing, double seconds)
    {
        var path = ProjectSettings.GlobalizePath(folder);
        var announced = ++_announced;
        // Stopped, so an earlier notice's timer cannot clear this one while gh is still at work.
        _clear.Stop();
        Text = $"Feedback saved to {path}, filing a GitHub issue";
        Show();
        var result = await filing;
        if (announced == _announced)
        {
            Text = result.Notice(path);
            _clear.Start(seconds);
        }

        if (result.BoardProblem is { } problem)
        {
            GD.PushWarning($"The feedback issue was filed but not set to Backlog: {problem}");
        }
    }

    private void Clear()
    {
        Text = string.Empty;
        Hide();
    }
}
