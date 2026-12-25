namespace WriteOff.Core.Story;

/// <summary>The notice the player gets as they read a fragment.</summary>
public static class StoryNotice
{
    /// <summary>
    /// What to say once <paramref name="read"/> are new to the log: that the words were read, and for each place they
    /// name, that it is on the ring map now. Empty when nothing is new.
    /// </summary>
    public static string Of(StoryTunables story, IReadOnlyList<Fragment> read) =>
        string.Join(' ', read.Select(fragment => Line(story, fragment)));

    private static string Line(StoryTunables story, Fragment fragment) =>
        fragment.Place is { } place
            ? $"Read it. The words name a place, {story.AnchorOf(place).Name}. It is marked on your ring map."
            : "Read it. It is written down.";
}
