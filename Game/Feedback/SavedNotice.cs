using Godot;

namespace WriteOff.Game.Feedback;

/// <summary>The line that tells the player where their feedback went, for a few seconds after it is saved.</summary>
public partial class SavedNotice : Label
{
    // One timer for every notice, so a newer notice restarts it rather than being cleared by an older one's.
    // It inherits the form's process mode, so it counts down while play is paused.
    private readonly Timer _clear = new() { OneShot = true };

    public override void _Ready()
    {
        AddChild(_clear);
        _clear.Timeout += Clear;
    }

    /// <summary>Names the folder a report went to, and clears the line after <paramref name="seconds"/>.</summary>
    public void Announce(string folder, double seconds)
    {
        Text = $"Feedback saved to {ProjectSettings.GlobalizePath(folder)}";
        _clear.Start(seconds);
    }

    private void Clear() => Text = string.Empty;
}
