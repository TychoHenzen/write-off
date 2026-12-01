using Godot;

namespace WriteOff.Game.Feedback;

/// <summary>The line that tells the player where their feedback went, for a few seconds after it is saved.</summary>
public partial class SavedNotice : Label
{
    /// <summary>Names the folder a report went to, and clears the line after <paramref name="seconds"/>.</summary>
    public void Announce(string folder, double seconds)
    {
        Text = $"Feedback saved to {ProjectSettings.GlobalizePath(folder)}";
        GetTree().CreateTimer(seconds).Timeout += Clear;
    }

    private void Clear() => Text = string.Empty;
}
